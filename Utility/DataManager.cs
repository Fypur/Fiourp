using AsepriteDotNet.Aseprite;
using AsepriteDotNet.Aseprite.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Aseprite;
using MonoGame.Aseprite.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;

namespace Fiourp
{
    public class AsepriteData
    {
        public Texture2D[] Frames;
        public string[] FrameTags;
        public float[] Delays;
        public List<Animation.Slice> Slices;
    }

    public static class DataManager
    {
        public static ContentManager Content = Engine.Content;
        public static string contentDirName = new DirectoryInfo(Content.RootDirectory).FullName;

        public static Dictionary<string, Texture2D> Textures = new();
        public static Dictionary<string, Texture2D> Objects = new();
        public static Dictionary<string, Effect> PixelShaders = new();
        public static Dictionary<string, Dictionary<string, SpriteFont>> Fonts = LoadFonts();

        private static Dictionary<string, AsepriteData> asepriteFiles = new();

        public static Texture2D GetTexture(string textureID)
            => Textures[textureID];

        public static void Initialize(string animationsXmlPath)
        {
            LoadGraphics();

            if (animationsXmlPath != "")
                LoadAnimations(animationsXmlPath);
        }

        public static Texture2D Load(string path)
        {
            if (Textures.TryGetValue(path, out Texture2D texture))
                return texture;

            object loaded = Content.Load<object>(path);

            if (loaded is AsepriteFile)
                texture = LoadAseprite(path).Frames[0];
            else
                texture = loaded as Texture2D ?? throw new Exception("File was not found under the right format");

            Textures[path] = texture;
            return texture;
        }

        public static AsepriteData LoadAseprite(string path)
        {
            if (asepriteFiles.TryGetValue(path, out AsepriteData data))
                return data;

            data = CreateAsepriteData(Content.Load<AsepriteFile>(path));
            asepriteFiles[path] = data;
            return data;
        }

        private static AsepriteData CreateAsepriteData(AsepriteFile file)
        {
            AsepriteData data = new AsepriteData();

            data.Frames = new Texture2D[file.Frames.Length];
            data.Delays = new float[file.Frames.Length];
            for (int i = 0; i < file.Frames.Length; i++)
            {
                data.Frames[i] = file.CreateSprite(Engine.Graphics.GraphicsDevice, i, true, false, false).TextureRegion.Texture;
                data.Delays[i] = (float)file.Frames[i].Duration.TotalSeconds;
            }

            data.FrameTags = new string[file.Frames.Length];
            foreach (AsepriteTag tag in file.Tags)
                for (int i = tag.From; i <= tag.To; i++)
                    data.FrameTags[i] = tag.Name;

            data.Slices = new List<Animation.Slice>();
            foreach (AsepriteSlice slice in file.Slices)
            {
                var bounds = slice.Keys[0].Bounds;
                data.Slices.Add(new Animation.Slice(slice.Name, new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height), slice.UserData.Color.Value.ToXnaColor()));
            }

            return data;
        }

        private static void LoadGraphics()
        {
            string graphicsDir = Content.RootDirectory + "/Graphics";
            if (!Directory.Exists(graphicsDir))
                return;

            foreach (string file in Directory.GetFiles(graphicsDir, "*", SearchOption.AllDirectories))
            {
                string key = Path.ChangeExtension(Path.GetRelativePath(graphicsDir, file), null).Replace('\\', '/');
                object loaded = Content.Load<object>("Graphics/" + key);

                if (loaded is Texture2D texture)
                    AddTexture(key, texture);
                else if (loaded is AsepriteFile)
                    AddAsepriteFrames(key);
                else if (loaded is Effect shader)
                    PixelShaders[key.Substring(key.LastIndexOf("PixelShaders/") + "PixelShaders/".Length)] = shader;
            }
        }

        private static void AddAsepriteFrames(string key)
        {
            Texture2D[] frames = LoadAseprite("Graphics/" + key).Frames;

            if (frames.Length == 1)
                AddTexture(key, frames[0]);

            for (int i = 0; i < frames.Length; i++)
                AddTexture(key + (i + 1), frames[i]);
        }

        private static void AddTexture(string key, Texture2D texture)
        {
            Textures[key] = texture;

            if (key.StartsWith("Objects/"))
                Objects[key.Substring("Objects/".Length)] = texture;
        }

        private static void LoadAnimations(string xmlPath)
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(File.ReadAllText(xmlPath));
            LoadAnimationFolder("Graphics", doc["Sprites"]["Animations"]);
        }

        private static void LoadAnimationFolder(string folderPath, XmlElement folder)
        {
            foreach (XmlElement element in folder)
            {
                string path = CombinePath(folderPath, element.GetAttribute("path"));

                if (element.Name == "Folder")
                    LoadAnimationFolder(path, element);
                else
                    AnimData.All[element.Name] = LoadAnimData(path, element);
            }
        }

        private static AnimData LoadAnimData(string path, XmlElement element)
        {
            AnimData animData = new AnimData();

            foreach (XmlElement animation in element)
                animData.Animations[animation.GetAttribute("id")] = LoadAnimation(path, animation);

            animData.StartAnimationId = element.GetAttribute("start");
            return animData;
        }

        private static Animation LoadAnimation(string path, XmlElement element)
        {
            AsepriteData data = LoadAseprite(CombinePath(path, element.GetAttribute("path")));
            string goTo = element.GetAttribute("goto");
            float[] delays = LoadAnimationDelays(element, data);

            if (element.Name != "Loop")
                return new Animation(data, delays, goTo);

            if (goTo == "")
                goTo = element.GetAttribute("id");

            int loopAmount = int.TryParse(element.GetAttribute("loop"), out int loop) ? loop : 1;
            return new Animation(data, delays, goTo, true, loopAmount);
        }

        private static float[] LoadAnimationDelays(XmlElement element, AsepriteData data)
        {
            string delay = element.GetAttribute("delay");

            if (delay == "")
                return data.Delays;

            return Enumerable.Repeat(float.Parse(delay, CultureInfo.InvariantCulture), data.Frames.Length).ToArray();
        }

        private static string CombinePath(string path, string subPath)
            => subPath == "" ? path : path + "/" + subPath;

        private static Dictionary<string, Dictionary<string, SpriteFont>> LoadFonts()
        {
            if (!Directory.Exists(Content.RootDirectory + "/Fonts"))
                return null;

            DirectoryInfo dir = new DirectoryInfo(Content.RootDirectory + "/Fonts");

            Dictionary<string, Dictionary<string, SpriteFont>> d = new Dictionary<string, Dictionary<string, SpriteFont>>();

            foreach (DirectoryInfo directory in dir.GetDirectories())
            {
                string key = Path.GetFileNameWithoutExtension(directory.Name);
                d[key] = new Dictionary<string, SpriteFont>();

                foreach (FileInfo file in directory.GetFiles())
                {
                    string fileName = Path.GetFileNameWithoutExtension(file.Name);
                    d[key][fileName] = Content.Load<SpriteFont>("./Fonts/" + directory.Name + "/" + fileName);
                }
            }

            return d;
        }

        public static string[] GetAllFMODBanksPaths()
        {
            if (!Directory.Exists(Content.RootDirectory + "/Audio/Desktop"))
                return new string[] { };

            DirectoryInfo dir = new DirectoryInfo(Content.RootDirectory + "/Audio/Desktop");
            List<string> paths = new();

            foreach (FileInfo f in dir.GetFiles())
            {
                if (f.Extension == ".bank")
                    paths.Add(f.FullName);
            }

            return paths.ToArray();
        }
    }
}
