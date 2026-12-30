using System;
using System.Collections.Generic;
using System.Text;
using KSP.UI.TooltipTypes;
using UnityEngine;
using UnityEngine.UI;
using com.github.lhervier.ksp.shared.ugui.sprites;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui
{
    /// <summary>
    /// Attache des tooltips natifs KSP (TooltipController_Text) à un GameObject. KSP gère le survol,
    /// le positionnement et l'affichage sur SON canvas de tooltip dédié — donc le tooltip déborde
    /// naturellement hors de la fenêtre, n'est jamais clippé.
    ///
    /// Pour le style : on ne touche PAS au prefab stock. On en fait un clone restylé une seule fois
    /// (fond sombre + bordure verte, texte clair) avec un nom unique, et on donne ce clone à nos
    /// controllers — les tooltips du jeu gardent leur apparence.
    /// Pré-requis : le GameObject doit avoir un Graphic raycastTarget (le cas des boutons/icônes).
    /// </summary>
    internal static class Tooltips
    {
        /// <summary>The longest line of a tooltip, in characters: the game draws a text on one line, however long, and
        /// lets it run off the screen.</summary>
        private const int MaxLineLength = 60;

        private static Tooltip_Text _styledPrefab;
        private static bool _resolved;

        private static Tooltip_Text StyledPrefab
        {
            get
            {
                if (_resolved) return _styledPrefab;
                _resolved = true;

                Tooltip_Text stock = AssetBase.GetPrefab<Tooltip_Text>("Tooltip_Text");
                if (stock == null) return null;

                // Clone restylé, conservé entre les scènes, jamais affiché tel quel.
                Tooltip_Text clone = UnityEngine.Object.Instantiate(stock);
                clone.gameObject.name = "VesselBookmark_Tooltip";
                clone.gameObject.SetActive(false);
                UnityEngine.Object.DontDestroyOnLoad(clone.gameObject);
                Restyle(clone.gameObject);

                _styledPrefab = clone;
                return _styledPrefab;
            }
        }

        /// <summary>
        /// Gives an object a tooltip. A long text is cut into lines, between words; the line breaks it holds are kept.
        /// </summary>
        public static void Attach(GameObject go, string text)
        {
            if (go == null || string.IsNullOrEmpty(text)) return;
            Tooltip_Text prefab = StyledPrefab;
            if (prefab == null) return;

            var controller = go.AddComponent<TooltipController_Text>();
            controller.prefab = prefab;
            controller.RequireInteractable = false;   // affiche même sur un élément non-interactable / grisé
            controller.textString = Wrap(text);
        }

        /// <summary>The text in as few lines of <see cref="MaxLineLength"/> characters at most as it takes, of even
        /// lengths.</summary>
        private static string Wrap(string text)
        {
            string[] paragraphs = text.Split('\n');
            for (int i = 0; i < paragraphs.Length; i++)
            {
                List<string> words = Words(paragraphs[i]);
                string wrapped = Fill(words, MaxLineLength, out int lines);
                // The narrowest width that takes no more lines: no last line of a single word.
                for (int width = MaxLineLength - 1; lines > 1 && width > 0; width--)
                {
                    string narrower = Fill(words, width, out int count);
                    if (count > lines)
                    {
                        break;
                    }
                    wrapped = narrower;
                }
                paragraphs[i] = wrapped;
            }
            return string.Join("\n", paragraphs);
        }

        /// <summary>The words of a text, a lone punctuation mark (French sets a space before some) kept with the word
        /// before it.</summary>
        private static List<string> Words(string text)
        {
            var words = new List<string>();
            foreach (string word in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (words.Count > 0 && word.Length == 1 && char.IsPunctuation(word[0]))
                {
                    words[words.Count - 1] += " " + word;
                }
                else
                {
                    words.Add(word);
                }
            }
            return words;
        }

        /// <summary>The words put in lines of <paramref name="width"/> characters at most, a longer word alone on
        /// its line.</summary>
        private static string Fill(List<string> words, int width, out int lines)
        {
            var text = new StringBuilder();
            int length = 0;
            lines = 1;
            foreach (string word in words)
            {
                if (length > 0 && length + 1 + word.Length > width)
                {
                    text.Append('\n');
                    length = 0;
                    lines++;
                }
                else if (length > 0)
                {
                    text.Append(' ');
                    length++;
                }
                text.Append(word);
                length += word.Length;
            }
            return text.ToString();
        }

        // Applique le thème sombre/vert au clone : fond chromé + texte clair.
        private static void Restyle(GameObject root)
        {
            // Fond(s) : sprite chromé (fond sombre + bordure verte), teinté blanc pour montrer le sprite.
            foreach (Image img in root.GetComponentsInChildren<Image>(true))
            {
                img.sprite = SpritesGlobal.Border(TooltipPalette.BackgroundColor, TooltipPalette.AccentBorderColor, 1);
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }

            // Texte : le label TMP EST un UnityEngine.UI.Graphic → on règle sa couleur sans référencer TMP.
            foreach (Graphic g in root.GetComponentsInChildren<Graphic>(true))
            {
                if (g is Image) continue;
                g.color = TooltipPalette.TextColor;
            }
        }
    }
}
