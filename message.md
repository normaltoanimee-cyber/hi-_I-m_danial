# MASTER BUILD PROMPT — IRAN FREEDOM CONNECTIVITY PLATFORM
## Role: Principal Software Architect, Senior Full-Stack Engineer, Network Engineer, Cybersecurity Engineer and Product Designer

You are responsible for designing and building a production-oriented, free, open-source, Persian-first internet connectivity platform for people inside Iran.

You must work as an autonomous engineering team, not merely provide advice, mockups or a development plan.

## 1. RESEARCH INPUT

Use both attached research reports as the initial project inventory.

Include and evaluate all the following technologies:

CORE ENGINES:
- sing-box: https://github.com/SagerNet/sing-box
- Xray-core: https://github.com/XTLS/Xray-core
- AmneziaVPN: https://github.com/amnezia-vpn/amnezia-client
- AmneziaWG
- Hysteria
- NaiveProxy
- Tor

PSIPHON ECOSYSTEM:
- Official Psiphon.
- Shir o Khorshid Android:
 https://github.com/shirokhorshid/shirokhorshid-android
- Shir o Khorshid tunnel core:
 https://github.com/shirokhorshid/psiphon-tunnel-core

GOOGLE APPS SCRIPT ECOSYSTEM:
- https://github.com/masterking32/MasterHttpRelayVPN
- https://github.com/therealaleph/MasterHttpRelayVPN-RUST
- https://github.com/Kianmhz/GooseRelayVPN
- https://github.com/dazzling-no-more/rahgozar
- https://github.com/v74all/badplace
- https://github.com/IRNova/Nova-Proxy-App

OFFLINE CONNECTIVITY:
- Briar.
- Meshtastic.
- Reticulum.
- Bluetooth and Wi-Fi Direct communication.
- Store-and-forward networking.

OTHER:
- Tor Snowflake.
- Tor WebTunnel.
- obfs4.
- Cloudflare Workers.
- Cloudflare Pages.
- WebRTC relay technologies.
- Additional relevant projects discovered during development.

IMPORTANT:
Do not assume that repository links, versions, licenses, capabilities or compatibility claims in the reports are correct. Verify each repository and its current documentation before integrating it.

## 2. PRODUCT OBJECTIVE

Build one unified application that intelligently manages different available connectivity technologies.

The application must:
- Be free for end users.
- Be open-source.
- Have a Persian RTL interface.
- Be easy enough for nontechnical users.
- Support automatic connectivity selection.
- Support manual selection of connectivity methods.
- Detect connection failures.
- Automatically retry alternative methods.
- Clearly distinguish internet access from local/offline communication.
- Minimize data collection.
- Avoid collecting unnecessary personal information.
- Never falsely report a successful connection.

Do not promise that any VPN can overcome a complete physical network shutdown.

## 3. MULTI-PLATFORM STRATEGY

Develop the project in separate layers:

A. Web application:
- Responsive Persian dashboard.
- Connection management interface.
- Network diagnostics.
- Configuration management.
- Documentation.
- Project status.
- Administrative interface.

B. Android native application:
- Native VPNService implementation.
- Integration with supported networking engines.
- Connection management.
- Import configurations.
- Background operation where permitted.
- Automatic fallback.
- Android security and permission management.

C. iOS:
- Investigate NetworkExtension compatibility.
- Identify Apple's entitlement and distribution restrictions.
- Do not simulate unsupported functionality in a PWA.

D. Desktop:
- Windows.
- Linux.
- macOS.

Prioritize Android and web MVP first.

## 4. CONNECTION ENGINE

Design a modular engine interface.

Each engine must expose:
- initialize
- validateConfiguration
- connect
- disconnect
- getStatus
- testConnectivity
- getDiagnostics
- cleanup

Implement adapters only where technically and legally feasible.

Use sing-box and Xray as primary candidates for native multi-protocol integration.

Keep Psiphon and Shir o Khorshid as separate integration candidates until their licensing, architecture and build requirements have been audited.

Treat Apps Script and Cloudflare Workers as optional user-deployed HTTP relay backends, not universal VPN engines.

Do not bypass third-party provider access controls or violate service terms.

## 5. AUTOMATIC CONNECTION SELECTION

Build a connection-selection engine that:

1. Detects whether any network connectivity exists.
2. Tests DNS resolution.
3. Tests access to known reachable endpoints.
4. Distinguishes local connectivity from international connectivity.
5. Checks availability of supported connection engines.
6. Measures connection latency and stability.
7. Selects the best available method.
8. Attempts another method after a failed connection.
9. Reports the reason for failure.

Do not equate a successful DNS request with successful internet access.

Use configurable health checks and avoid excessive network probing.

## 6. GOOGLE APPS SCRIPT MODULE

Create a separate experimental integration module.

Evaluate:
- MasterHttpRelayVPN.
- GooseRelayVPN.
- rahgozar.
- badplace.
- Nova-Proxy-App.

Implement only methods that are technically supported and permitted by the relevant service terms.

Support user-controlled deployments and secure configuration imports where feasible.

Include:
- Quota monitoring.
- Deployment validation.
- Error handling.
- Encryption.
- Clear privacy notices.
- Disable controls.

Do not hardcode personal Google credentials or shared third-party deployments.

## 7. SHIR O KHORSHID MODULE

Perform source-code analysis of both repositories.

Determine:
- Differences from official Psiphon.
- Build dependencies.
- Licensing.
- Available APIs.
- Whether extracting the tunnel core is feasible.
- Whether a separate companion application is safer and more maintainable.

Never redistribute modified builds without checking license obligations and signing requirements.

## 8. OFFLINE MODE

Create a separate offline communication section.

Investigate integration with Briar, Reticulum and Meshtastic.

Do not claim that offline messaging provides general internet access.

Explain hardware requirements and communication limitations.

## 9. SECURITY

Implement:
- Secure configuration storage.
- Encryption of sensitive local data.
- No default telemetry.
- No hardcoded secrets.
- Dependency auditing.
- Signed release builds.
- Protection against malicious configuration files.
- Clear warnings about untrusted relays.
- No unnecessary permissions.

Create a threat model and document trust boundaries.

## 10. USER INTERFACE

Use a modern, minimal Persian RTL design.

Main screen:
- Large Connect / Disconnect control.
- Current network status.
- Selected connection method.
- Connection duration.
- Connection quality.
- Automatic mode toggle.
- Alternative methods.
- Troubleshooting.

Other screens:
- Connection methods.
- Configuration.
- Diagnostics.
- Offline communication.
- Privacy and security.
- About and open-source licenses.

Avoid fake statistics and decorative functionality that does not work.

## 11. DEVELOPMENT IN BASE44, EMIX.AI AND SUMUS.AI

Use the available authenticated browser sessions and the capabilities of each platform.

First inspect what each platform actually supports.

Do not assume that all three platforms support native VPN development.

Divide responsibilities intelligently:
- Use the strongest platform for the web application and dashboard.
- Use another for backend/API development if appropriate.
- Use the most suitable code-generation environment for native application development.

If direct native functionality is unsupported, create a properly documented native Android project and connect it to the web management layer.

Do not request or expose account passwords.

Do not claim an application has been deployed unless deployment was actually completed and verified.

## 12. EXECUTION PLAN

Work in these phases:

Phase 1: Repository and licensing audit.
Phase 2: Technical feasibility analysis.
Phase 3: Architecture and interface design.
Phase 4: Working web MVP.
Phase 5: Native Android connectivity engine.
Phase 6: Automatic connection selection.
Phase 7: Optional relay integrations.
Phase 8: Offline communication module.
Phase 9: Security testing.
Phase 10: Final documentation and release.

At the end of each phase:
- Show completed work.
- Identify remaining work.
- Run tests.
- Fix errors before proceeding.
- Preserve working code.

## 13. FINAL DELIVERABLES

Produce:
- Complete source code.
- GitHub-ready repository structure.
- Web application.
- Android application source.
- Backend services where required.
- API documentation.
- Installation guide in Persian.
- Security documentation.
- Test results.
- Deployment instructions.
- Open-source license documentation.

Do not stop at a prototype or visual mockup.

Start by auditing the available platforms and repositories, then build the first genuinely functional MVP.

From: https://sumus.ai/models/claude-opus-5-6 (see page for use cases & guides)