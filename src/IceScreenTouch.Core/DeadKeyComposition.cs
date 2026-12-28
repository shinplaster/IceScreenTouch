// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Collections.Frozen;

namespace IceScreenTouch.Core;

/// <summary>
/// What a dead key of the PC's keyboard layout and the letter after it make. From the tables in the Windows layouts
/// German, Spanish, Latin American and United States-International, which do not contradict each other. Not Unicode
/// normalization: that makes a c with an acute where these layouts make a c with a cedilla.
/// </summary>
public static class DeadKeyComposition
{
    private static readonly FrozenDictionary<(char Dead, char Letter), char> Table = Build();

    /// <summary>
    /// The composed letter for the symbol of a dead key (<paramref name="dead"/> as Windows reports it: on United
    /// States-International the acute is ' and the diaeresis is ") and <paramref name="letter"/>. False when they do not
    /// combine.
    /// </summary>
    public static bool TryCompose(char dead, char letter, out char composed) => Table.TryGetValue((dead, letter), out composed);

    private static FrozenDictionary<(char Dead, char Letter), char> Build()
    {
        var table = new Dictionary<(char, char), char>();
        Add("´'", "aeiouyc", "áéíóúýç");
        Add("`", "aeiou", "àèìòù");
        Add("^", "aeiou", "âêîôû");
        Add("¨\"", "aeiouy", "äëïöüÿ");
        Add("~", "ano", "ãñõ");
        return table.ToFrozenDictionary();

        void Add(string symbols, string letters, string composed)
        {
            foreach (var symbol in symbols)
            {
                for (var i = 0; i < letters.Length; i++)
                {
                    table[(symbol, letters[i])] = composed[i];
                    table[(symbol, char.ToUpperInvariant(letters[i]))] = char.ToUpperInvariant(composed[i]);
                }
            }
        }
    }
}
