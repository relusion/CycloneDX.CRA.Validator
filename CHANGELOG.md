# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-02-09

### Added
- Full validation of CycloneDX SBOMs against BSI TR-03183-2 v2.1.0
- 23 validation rules across 4 categories:
  - 4 Structural rules (TR-T1 through TR-T4)
  - 6 SBOM-level rules (TR-S1 through TR-S6)
  - 8 Component-level rules (TR-C1 through TR-C8)
  - 5 BSI Taxonomy rules (TR-P1 through TR-P5)
- Two-phase execution: structural gate (blocking) followed by SBOM + component + BSI rules
- JSON and XML input format support with auto-detection
- Embedded SPDX license list for offline license validation
- SPDX expression parser supporting AND/OR/WITH operators and LicenseRef-* identifiers
- Strict mode (promotes warnings to errors)
- Rule suppression (skip specific rules by ID)
- Primary component validation toggle
- Report formatters: Text (human-readable) and JSON
- CLI tool (`cra-validate`) with System.CommandLine
  - Exit codes: 0 (pass), 1 (fail), 2 (input error)
  - Options: --format, --strict, --suppress, --verbose, --quiet, --output
- Multi-targeting: net8.0 + netstandard2.0 (library), net8.0 (CLI tool)
- 177+ unit and integration tests
