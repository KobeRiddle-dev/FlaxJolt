## Problem and proposed approach
 
Deliver Jolt as a native-code Flax plugin in a new repository, with no edits to the Flax Engine or other existing repositories. Follow the plugin project structure in `FlaxEngine/ExamplePlugin` and its plugin documentation. Use the plugin build module to contribute native code/dependencies and the existing `Physics.SetupPhysicsBackend` extension point to select/link the backend. Keep the engine-facing API and PhysX implementation untouched, and make unsupported optional features explicit rather than silently emulating them.
 
 ## Todos
 
1. Create a native-code Flax plugin project in a separate repository following the plugin documentation and `ExamplePlugin` structure; verify how its `GameModule.Setup(BuildOptions)` can access/configure `Physics.SetupPhysicsBackend`.
2. Package Jolt and backend C++ code in the plugin, and configure dependencies/definitions through the hook so exactly one implementation of `PhysicsBackend` is linked without source changes to Flax Engine.
 3. Implement lifecycle, scene stepping, actor/shape/material ownership, collision filters, and event conversion.
 4. Add collision cooking/resources and scene queries; then implement joints and character controllers with explicit feature-gap behavior.
 5. Add plugin-level tests/samples and validate supported engine versions, platform builds, and optional feature gating.

 ## Notes and considerations
 
 - `PhysicsBackend.h` is a large static façade using opaque `void*` handles. The PhysX implementation defines those façade methods in `PhysX/PhysicsBackendPhysX.cpp`; `PhysicsBackendEmpty.cpp` is the no-physics implementation.
- `Physics.Build.cs` documents `SetupPhysicsBackend` as the custom-backend-plugin extension point. `ExamplePlugin` demonstrates a plugin project with a `GameModule` build script whose `Setup(BuildOptions)` can add dependencies/definitions, plus a target build script that registers the module. Confirm setup ordering and native source inclusion for the selected Flax plugin workflow.
 - `PhysicsBackendEmpty.cpp` supplies symbols when empty physics is selected. The plugin build configuration must prevent conflicting or missing `PhysicsBackend` definitions while replacing the PhysX/empty implementation without modifying engine files.
 - Jolt uses different coordinate, shape, query, filtering, lifecycle, and callback APIs; centralize conversions and avoid exposing Jolt types outside its backend.
 - The façade includes optional vehicles and cloth (`WITH_VEHICLE`, `WITH_CLOTH`), as well as runtime cooking. Decide feature support through existing build flags and explicit capability behavior.
 - Important parity risks include asynchronous simulation/request flushing, origin shifts, trigger/contact notifications, layer masks, material combination modes, character-controller movement, collision mesh cooking/serialization, and disposal order.
 - Use upstream Jolt licensing and Flax's third-party dependency/build conventions; review per-platform binaries or source-build requirements. Keep all deliverables and changes within the new plugin repository/package.
- References: [Flax plugin documentation](https://docs.flaxengine.com/manual/scripting/plugins/index.html?tabs=code-cpp) and [FlaxEngine/ExamplePlugin](https://github.com/FlaxEngine/ExamplePlugin).
