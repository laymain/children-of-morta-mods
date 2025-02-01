using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace MorePlayers.Resource
{
    public static class MorePlayersResources
    {
        private static readonly Assembly _assembly = Assembly.GetAssembly(typeof(MorePlayersResources));

        public static class Sprites
        {
            public static readonly IReadOnlyDictionary<string, Sprite> Cursors = new Dictionary<string, Sprite>
            {
                { "P3", _assembly.LoadTexture("MorePlayers.Assets.cursor_P3.png").ToSprite() },
                { "P4", _assembly.LoadTexture("MorePlayers.Assets.cursor_P4.png").ToSprite() }
            };

            public static readonly IReadOnlyDictionary<string, Sprite> Highlights = new Dictionary<string, Sprite>
            {
                { "P3", _assembly.LoadTexture("MorePlayers.Assets.highlight_P3.png").ToSprite() },
                { "P4", _assembly.LoadTexture("MorePlayers.Assets.highlight_P4.png").ToSprite() }
            };
        }

        private static Sprite ToSprite(this Texture2D texture)
        {
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(texture.width / 2f, texture.height / 2f));
            sprite.name = texture.name;
            return sprite;
        }

        private static Texture2D LoadTexture(this Assembly assembly, string name)
        {
            var texture = new Texture2D(2, 2) { name = name, filterMode = FilterMode.Point };
            texture.LoadImage(assembly.GetManifestResourceStream(name).ReadAllBytes());
            texture.Apply();
            return texture;
        }

        private static byte[] ReadAllBytes(this Stream stream)
        {
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
    }
}
