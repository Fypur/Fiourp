using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Fiourp
{
    public class Coroutine : Component
    {
        public IEnumerator Enumerator;
        private const float waitTolerance = 0.0001f; //Adding up frame times doesn't land exactly on the wait

        private float waitTimer;
        private bool isTimer;
        private Func<bool> pausedUntil;

        private Stack<IEnumerator> stack;

        public Coroutine(IEnumerator enumerator)
        {
            Enumerator = enumerator;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerators">The Enumerators in order of execution</param>
        public Coroutine(params IEnumerator[] enumerators)
        {
            Array.Reverse(enumerators);
            stack = new Stack<IEnumerator>(enumerators);
            Enumerator = stack.Pop();
        }

        public Coroutine(Stack<IEnumerator> stack)
        {
            this.stack = stack;
            Enumerator = stack.Pop();
        }

        public struct WaitForSeconds
        {
            public float Time;
            public WaitForSeconds(float time) { Time = time; }
        }

        public struct PausedUntil
        {
            public Func<bool> Until;
            public PausedUntil(Func<bool> pausedUntil) { Until = pausedUntil; }
        }

        public override void Update()
        {
            if (pausedUntil != null && !pausedUntil())
                return;
            else
                pausedUntil = null;

            if (waitTimer > 0)
            {
                if (isTimer)
                    waitTimer -= Engine.Deltatime;
                else
                    waitTimer--;

                if (waitTimer > waitTolerance)
                    return;

                waitTimer = 0;
            }

            if (Step())
            {
                if (Enumerator.Current == null)
                {
                    waitTimer = 0;
                    isTimer = false;
                }
                else if (Enumerator.Current is int)
                {
                    waitTimer = (int)Enumerator.Current;
                    isTimer = false;
                }
                else if (Enumerator.Current is WaitForSeconds wait)
                {
                    waitTimer = wait.Time;
                    isTimer = true;
                }
                else if (Enumerator.Current is PausedUntil paused)
                {
                    pausedUntil = paused.Until;
                    waitTimer = 0;
                    isTimer = false;
                }
            }
            else if (ParentEntity != null)
                SelfDestroy();
            else Enumerator = null;
        }

        //A yielded IEnumerator runs until it's done before the one that yielded it resumes. Entering and leaving it doesn't take a frame
        private bool Step()
        {
            while (true)
            {
                if (Enumerator.MoveNext())
                {
                    if (Enumerator.Current is not IEnumerator nested)
                        return true;

                    stack ??= new Stack<IEnumerator>();
                    stack.Push(Enumerator);
                    Enumerator = nested;
                }
                else if (stack != null && stack.Count > 0)
                    Enumerator = stack.Pop();
                else
                    return false;
            }
        }

        public static IEnumerator WaitFrames(int frames)
        {
            yield return frames;
        }

        public static IEnumerator WaitFramesThen(int frames, Action action)
        {
            yield return frames;
            action();
        }

        public static IEnumerator WaitSeconds(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        public static IEnumerator WaitSecondsThen(float seconds, Action action)
        {
            yield return new WaitForSeconds(seconds);
            action();
        }

        public static IEnumerator WaitUntil(Func<bool> Until)
        {
            yield return new PausedUntil(Until);
        }

        public static IEnumerator Do(Action action)
        {
            action();
            yield return null;
        }

    }
}
