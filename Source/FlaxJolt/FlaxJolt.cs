using System;
using FlaxEngine;

namespace FlaxJolt
{
    /// <summary>
    /// The sample game plugin.
    /// </summary>
    /// <seealso cref="FlaxEngine.GamePlugin" />
    public class FlaxJolt : GamePlugin
    {
        /// <inheritdoc />
        public FlaxJolt()
        {
            _description = new PluginDescription
            {
                Name = "Flax Jolt",
                Category = "Other",
                Author = "Flax Engine",
                AuthorUrl = null,
                HomepageUrl = null,
                RepositoryUrl = "https://github.com/KobeRiddle-dev/FlaxJolt",
                Description = "A Jolt physics backend for Flax Engine.",
                Version = new Version(1, 0),
                IsAlpha = false,
                IsBeta = false,
            };
        }

        /// <inheritdoc />
        public override void Initialize()
        {
            base.Initialize();

            Debug.Log("Hello from plugin code!");
        }

        /// <inheritdoc />
        public override void Deinitialize()
        {
            // Use it to cleanup data

            base.Deinitialize();
        }
    }
}
