// ReSharper disable UnusedMember.Global


using System;
using System.Collections.Generic;
using JetBrains.Annotations;


namespace Ambilab.Utils
{
    /// <summary>
    ///     A sprite that can be animated, supporting various play modes and frame-based animation.
    /// </summary>
    /// <remarks>
    ///     This class manages sprite animations with features like looping, ping-pong, and one-time playback.
    ///     It handles frame timing and provides methods for rendering and updating the animation state.
    /// </remarks>
    public sealed class AnimatedSprite
    {
        /// <summary>
        ///     The position of the sprite in 2D space.
        /// </summary>
        private readonly Vector2i position;

        private readonly List<AnimatedSpriteFrame> frames;

        private int frameIdx;
        private ulong lastT;
        private bool pingPongDirForward = true;

        internal AnimatedSpritePlayMode playMode;


        /// <summary>
        ///     Initializes a new instance of the <see cref="AnimatedSprite" /> class.
        /// </summary>
        public AnimatedSprite()
        {
            position = Vector2i.zero;
            frameIdx = 0;
        }


        /// <summary>
        ///     Initializes a new instance of the <c>AnimatedSprite</c> class with specified frames and play mode.
        /// </summary>
        /// <param name="frames">The list of frames for the animated sprite.</param>
        /// <param name="playMode">The mode of playing the animation.</param>
        /// <seealso cref="AnimatedSpritePlayMode" />
        private AnimatedSprite([CanBeNull] List<AnimatedSpriteFrame> frames, AnimatedSpritePlayMode playMode)
        {
            this.frames = frames;
            this.playMode = playMode;
        }


        /// <summary>
        ///     Clones this instance.
        /// </summary>
        /// <returns>A clone of this instance.</returns>
        [NotNull]
        public AnimatedSprite Clone()
        {
            return frames == null
                ? new AnimatedSprite()
                : new AnimatedSprite(new List<AnimatedSpriteFrame>(frames), playMode);
        }


        /// <summary>
        ///     Loops the animation from the first frame.
        /// </summary>
        internal void LoopFromStart()
        {
            lastT = RB.Ticks;
            frameIdx = 0;
            playMode = AnimatedSpritePlayMode.Loop;
        }


        /// <summary>
        ///     Draws the animation.
        /// </summary>
        internal void Render()
        {
            RenderSpriteAtPosition(position);
        }


        /// <summary>
        ///     Renders the sprite at the given position, ignoring the position in the <c>Position</c> property.
        /// </summary>
        /// <param name="pos">The position.</param>
        internal void Render(Vector2i pos)
        {
            RenderSpriteAtPosition(pos);
        }


        /// <summary>
        ///     Renders the sprite at the given position and rotation, ignoring the position in the <c>Position</c>
        ///     property.
        /// </summary>
        /// <param name="pos">The position to render the sprite.</param>
        /// <param name="pivot">The pivot point for rotation.</param>
        /// <param name="rotation">The rotation angle in radians.</param>
        /// <remarks>
        ///     This method allows for more complex rendering scenarios where rotation is needed.
        ///     The pivot point determines the center of rotation for the sprite.
        /// </remarks>
        internal void Render(Vector2i pos, Vector2i pivot, float rotation)
        {
            var spriteToRender = GetSpriteToRender();

            if (spriteToRender.HasValue)
            {
                RB.DrawSprite(spriteToRender.Value, pos, pivot, rotation);
            }
        }


        /// <summary>
        ///     Restarts the animation from the first frame.
        /// </summary>
        internal void Restart()
        {
            lastT = RB.Ticks;
            frameIdx = 0;
        }


        /// <summary>
        ///     Seeks to a specified frame.
        /// </summary>
        /// <param name="f">The frame to seek to.</param>
        public void Seek(int f)
        {
            frameIdx = f;
        }


        /// <summary>
        ///     Updates the animation.
        /// </summary>
        /// <remarks>
        ///     This method should be called every frame to update the animation state.
        ///     It handles different play modes (Once, Loop, PingPong) and updates the current frame accordingly.
        /// </remarks>
        internal void Update()
        {
            if (IsUpdateNotRequired())
            {
                return;
            }

            lastT = RB.Ticks;

            switch (playMode)
            {
                case AnimatedSpritePlayMode.None:
                    break;

                case AnimatedSpritePlayMode.Once:
                    UpdateOnce();

                    break;

                case AnimatedSpritePlayMode.Loop:
                    UpdateLoop();

                    break;

                case AnimatedSpritePlayMode.PingPong:
                    UpdatePingPong();

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(playMode), playMode, null);
            }
        }


        /// <summary>
        ///     Decrements the frame index if it is greater than zero. If not, sets the ping-pong direction to forward.
        /// </summary>
        /// <returns>
        ///     The decremented frame index or current frame index.
        /// </returns>
        private int DecrementFrame()
        {
            if (frameIdx > 0)
            {
                return frameIdx - 1;
            }

            pingPongDirForward = true;

            return frameIdx;
        }


        /// <summary>
        ///     Gets the current sprite to be displayed.
        /// </summary>
        /// <returns>
        ///     The sprite to be displayed.
        /// </returns>
        [CanBeNull]
        private PackedSpriteID? GetSprite()
        {
            return frames != null && frameIdx >= 0 && frameIdx < frames.Count ? frames[frameIdx].SpriteID : null;
        }


        /// <summary>
        ///     Gets the sprite to render from the frames.
        /// </summary>
        /// <returns>
        ///     The ID of the packed sprite to render, or <c>null</c> if no frames to render from.
        /// </returns>
        [CanBeNull]
        private PackedSpriteID? GetSpriteToRender()
        {
            if (frames == null || frames.Count == 0)
            {
                return null;
            }

            return GetSprite();
        }


        /// <summary>
        ///     Increments the frame counter.
        /// </summary>
        /// <returns>
        ///     The incremented frame index. If the increment goes beyond the frame list count, does not increment
        ///     further and toggles the direction of 'ping pong' motion backwards.
        /// </returns>
        private int IncrementFrame()
        {
            if (frames != null && frameIdx < frames.Count - 1)
            {
                return frameIdx + 1;
            }

            pingPongDirForward = false;

            return frameIdx;
        }


        /// <summary>
        ///     Checks if an update is not required.
        /// </summary>
        /// <returns>
        ///     A boolean value indicating whether an update is not required. If <c>true</c>, it means no update is
        ///     necessary, otherwise an update is required.
        /// </returns>
        /// <remarks>
        ///     A situation where an update is not required may be when the <c>playMode</c> equals
        ///     <c>AnimatedSpritePlayMode.None</c>, frames is null, frames' count is zero, or the current <c>RB.Tick</c>
        ///     is less than <c>(_lastT + frames[_frameIdx].Tick)</c>.
        /// </remarks>
        private bool IsUpdateNotRequired()
        {
            return playMode == AnimatedSpritePlayMode.None || frames == null || frames.Count == 0 ||
                   RB.Ticks < lastT + frames[frameIdx].Tick;
        }


        /// <summary>
        ///     Renders a sprite at a specified position.
        /// </summary>
        /// <param name="pos">A <c>Vector2i</c> specifying where the sprite should be rendered.</param>
        private void RenderSpriteAtPosition(Vector2i pos)
        {
            var spriteToRender = GetSpriteToRender();

            if (spriteToRender.HasValue)
            {
                RB.DrawSprite(spriteToRender.Value, pos);
            }
        }


        /// <summary>
        ///     Updates the animation for loop mode.
        /// </summary>
        private void UpdateLoop()
        {
            frameIdx = frames == null || frameIdx < frames.Count - 1 ? frameIdx + 1 : 0;
        }


        /// <summary>
        ///     Updates the animation for once mode.
        /// </summary>
        private void UpdateOnce()
        {
            if (frames == null)
            {
                return;
            }

            if (frameIdx < frames.Count - 1)
            {
                frameIdx++;
            }
        }


        /// <summary>
        ///     Updates the animation for ping-pong mode.
        /// </summary>
        /// <remarks>
        ///     In ping-pong mode, the animation plays forward then backward continuously.
        ///     This method handles the logic for reversing the animation direction at the end points.
        /// </remarks>
        private void UpdatePingPong()
        {
            if (frames == null)
            {
                return;
            }

            frameIdx = pingPongDirForward ? IncrementFrame() : DecrementFrame();
        }
    }


    /// <summary>
    ///     The play mode of the animation.
    /// </summary>
    internal enum AnimatedSpritePlayMode
    {
        /// <summary>
        ///     The animation is not playing.
        /// </summary>
        None,

        /// <summary>
        ///     The animation will play once and then stop.
        /// </summary>
        Once,

        /// <summary>
        ///     The animation will loop forever.
        /// </summary>
        Loop,

        /// <summary>
        ///     The animation will play forward and then backward.
        /// </summary>
        PingPong
    }


    /// <summary>
    ///     A frame of an animated sprite.
    /// </summary>
    /// <remarks>
    ///     This struct represents a single frame in an animation sequence,
    ///     containing both the sprite to display and its duration.
    /// </remarks>
    internal readonly struct AnimatedSpriteFrame
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AnimatedSpriteFrame" /> struct.
        /// </summary>
        /// <param name="spriteID">The identifier of the packed sprite.</param>
        /// <param name="tick">The duration of the frame in ticks. Defaults to <see cref="Timing.Ticks2" />.</param>
        /// <seealso cref="PackedSpriteID" />
        public AnimatedSpriteFrame(PackedSpriteID spriteID, ulong tick = Timing.Ticks2)
        {
            SpriteID = spriteID;
            Tick = tick;
        }


        /// <summary>
        ///     Gets the identifier of the packed sprite.
        /// </summary>
        /// <value>
        ///     The packed sprite ID.
        /// </value>
        public PackedSpriteID SpriteID { get; }


        /// <summary>
        ///     Gets the frame duration in ticks.
        /// </summary>
        /// <value>
        ///     The tick value representing the frame duration.
        /// </value>
        public ulong Tick { get; }
    }
}
