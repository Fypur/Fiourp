using System.Collections.Generic;

namespace Fiourp
{
    public class AnimData
    {
        public static readonly Dictionary<string, AnimData> All = new();

        public readonly Dictionary<string, Animation> Animations = new();
        public string StartAnimationId;
    }
}
