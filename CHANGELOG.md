# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-01-01

### Added
- Initial public release
- English-Mongolian-Russian dictionary with 20 built-in words
- Search functionality across all languages
- Save favorite words locally
- Windows Forms UI with Mongolian language support
- Self-contained Windows 64-bit distribution (no .NET 9 runtime needed)
- Automatic GitHub Actions builds

### Technical
- Built with .NET 9
- SQLite database for word storage
- Cross-language search filtering
- Persistent user data in `%LOCALAPPDATA%\TolBichig\`
