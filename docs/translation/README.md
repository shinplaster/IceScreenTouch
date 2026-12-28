# Translations

How the text of IceScreen Touch is translated and kept in step. English is the source; the languages the app has are in `AppLanguage.Supported` (`src/IceScreenTouch.App/Resources/Loc.cs`), and the tests, the self-check and `tools/publish.ps1` go through that list.

| What | Where | Translated |
|---|---|---|
| Text of the app | `src/IceScreenTouch.App/Resources/Strings.resx` (English), `Strings.<code>.resx` | Yes |
| User guide | `docs/USER-GUIDE.md` (English), `docs/USER-GUIDE.<code>.md` | Yes |
| Microsoft Store listing | Partner Center (not in this repository) | Yes |
| Log, test details, messages of Windows and .NET, "Copy version info", Automation API and its documents, privacy policy, changelog | | No (some have a Japanese version) |

## Rules

- `glossary.json` has the names that stay as they are, the names of the keys and of the screens of iOS and Windows, and the words of the app. A `null` means that no official page or screen was found for the name: write a plain translation and keep the English name in parentheses. `unconfirmed` lists languages whose name still has to be compared with the screen.
- The `terms` and `names` are checked by the tests, in the app and in the user guide. The `vocabulary` is not (words change their form in a sentence): the reader of the translation looks at it. Its German, Spanish and Korean words are AI drafts.
- `exceptions` in `glossary.json` lists, by language, the texts that differ on purpose: the same text as English (`sameAsEnglish`), other outer spaces or line breaks (`spacing`), a term that the translation leaves out (`terms`; a chapter of the guide is `guide/<English anchor>`). An exception that is not needed any more fails the tests.
- Keep `{0}`, line breaks, and spaces at the start and the end: some texts are put after another one.
- Style: German uses "Sie", Spanish uses "tú" in one version for all regions, Korean uses 합니다 / 하세요. Buttons are infinitives in German and Spanish, nouns in Korean.
- The user guide does not recommend a receiver. A translation keeps the name order and the links, and adds no praise.
- The guide of a language other than English and Japanese has an `<a id>` for each place that a link leads to, with the English anchor (`<a id="installing-an-airplay-receiver"></a>` and so on) on a line of its own before the heading, because released builds open them.
- Every language that no person has checked says that it was translated by AI and where to report mistakes: the settings tab does it by itself (`AppLanguage.IsAiTranslated`), the guide before its first chapter.

## When the English text changes

`translations.lock.json` has a hash of the English text that each translation was made from, by language and text (by chapter for the guide). When the English text changes, the test `EveryTranslationFollowsTheEnglishTextOfToday` fails and names the translations to look at. Japanese is included; when a text was written in Japanese first, record it once the English one is settled.

1. Look at each translation it names, and change it if the meaning changed.
2. Record it:

   ```
   dotnet run --project tools/IceScreenTouch.Translations -- accept app ja KeysJapaneseHint HintPair
   dotnet run --project tools/IceScreenTouch.Translations -- accept guide ja typing
   ```

   `--all` in place of the names records everything that is open for the language. `check` lists what is open. A text that was removed is recorded the same way (its entry goes).

The record cannot tell whether somebody really looked. A pull request that changes `translations.lock.json` without the translation says why the translation is still right.

After a merge conflict in `translations.lock.json`, take either side, run `check`, and look at what it lists.

### Store listing

The listing is not in the repository, so the tests do not check it. When a release is prepared, export the listing in Partner Center as a CSV and run:

```
dotnet run --project tools/IceScreenTouch.Translations -- check --store listing.csv
dotnet run --project tools/IceScreenTouch.Translations -- accept store ja Description ReleaseNotes --store listing.csv
```

Search terms are left out: every language chooses its own. Screenshot captions are compared by number, so check first that each language has the screenshots in the same order (an export after an import has had them in different orders).

## Adding a language

1. `Strings.<code>.resx`, with every name of `Strings.resx`.
2. The code in `AppLanguage.Supported` and `AppLanguage.Choices`.
3. `docs/USER-GUIDE.<code>.md`, its line in the table of `AppInfo.cs`, and links between it and the guides of all other languages before the first chapter of each.
4. `<Resource Language="..." />` in `packaging/msix/Package.appxmanifest` (the Store then asks for a listing in that language).
5. In `glossary.json`, the language's word for each of the `terms` (German, Spanish and Korean are there), and its `exceptions` as far as the tests ask for them.
6. After the translation was read against the English text: `accept app <code> --all` and `accept guide <code> --all`. The link that step 3 added to the English guide counts as a change for the other languages: `accept guide <other code> "(top)"`, once their guides have it too.
