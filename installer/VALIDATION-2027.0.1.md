# Installer 2027.0.1 validation

- The PC installer uses the same restored Simplified Chinese confirmation-dialog asset as DS2ARM R1.2.0 build 119. The generated Chinese DAT0 SHA-256 is `3442897e7743c031b0bcc02c7b3ec18d89d46cefaa83fb11e7d3e4332a531af8`.
- On a Redmi tablet, DS2ARM build 119 passed the Chinese connection prompt, reached the main menu, and entered playable Severed gameplay. [DS2ARM R1.2.0](https://github.com/SomJsA/DeadSpace2-PC2ARM64/releases/tag/R1.2.0)
- A Windows fixture matched 89 archived file digests from installer 2026.12.30.31. The in-place upgrade passed 14 output checks. Uninstall restored the original DAT0 and preserved the synthetic save and game settings.
- Thirty archive safety checks, 27 audit checks, ten headless UI checks, and seven update compatibility checks passed.
- The reported Windows Continue and Load Game crash still awaits an in-game retest with the affected save.
