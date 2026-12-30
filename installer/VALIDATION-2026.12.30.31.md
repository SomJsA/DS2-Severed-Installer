# Installer 2026.12.30.31 validation

- An isolated upgrade from v2026.11.28.26 preserved the original backup and MarkerPatch settings. Switching from Simplified Chinese to English restored the original DAT0. Uninstall restored the base archives and preserved the synthetic save.
- The final executable repaired an installation from v2026.12.30.29 with a missing DAT2, reused its recorded Severed.marker, updated the game-folder manager, and passed upgrade and uninstall checks.
- An isolated Tieba β0.11 upgrade preserved a foreign DAT2. Uninstall restored the original β0.11 DAT0. A separate test with an unknown DAT3 failed the title-font check and preserved the original files.
- Thirty archive safety checks cover unknown DAT2 and DAT3 files, Russian language declarations, changed or missing backups, and rollback after a failed output check. Twenty-seven diagnostic checks passed, along with 346 adaptive layout checks, 194 update notice checks, 328 dialog layout checks, and 10 headless UI checks.
- DS2PC2ARM 1.0.9 recognized the English and Simplified Chinese Severed data produced by the installer in host-side Android import checks. Steam and EA samples both reported English, French, and Spanish text, English and French voice entries, and an English opening video sample.

These checks cover installation, file recovery, and data recognition. In-game acceptance, complete language-specific media, and the actual Russian depot are outside this test coverage.
