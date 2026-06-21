# Entitas ECS Pathfinding Sample

This Unity project is a code sample that demonstrates road-graph pathfinding implemented on top of the Entitas ECS framework. It focuses on how gameplay data is represented as ECS components, processed by systems, and grouped into feature pipelines.

The sample is not packaged as a finished game. It is meant to show the architecture around path requests, graph entities, movement over road segments, and spline-based path visualization.

## Demo Video

[Watch the project demo on YouTube](https://youtu.be/FcKjejt603c)

## Highlights

- Entitas-based ECS architecture with generated contexts, entities, matchers, and component APIs.
- Feature-oriented runtime composition through Entitas `Feature` groups.
- Scene-authored graph data: crossroads and roads are converted into ECS graph nodes and edges.
- Dijkstra-based shortest path calculation over weighted graph edges.
- Request-driven movement flow using ECS entities such as `CalculatePathRequest` and `MoveRoadMoverRequest`.
- Spline-backed movement and path rendering using Dreamteck Splines.
- Dependency injection and application state setup through VContainer.

## Tech Stack

- Entitas ECS
- VContainer
- Dreamteck Splines
- R3

## Entry Points

The project scenes are registered in Unity build settings:

- `Assets/GameFIles/Scenes/Boot.unity`
- `Assets/GameFIles/Scenes/MainMenu.unity`
- `Assets/GameFIles/Scenes/Core.unity`

The main runtime entry points are:

- `Bootstrap` starts the application, initializes logging, and enters the bootstrap state.
- `BootstrapInstaller` registers project-level services, Entitas contexts, factories, state machine states, and infrastructure dependencies.
- `ProjectLifetimeScope` applies project-level VContainer installers.
- `GameSceneLifetimeScope` configures the core scene scope and enters `CoreEnterState`.

## Runtime Flow

1. `Boot.unity` creates the project scope and runs `Bootstrap`.
2. The game state machine enters `BootstrapState`, loads static data, initializes the loading view, and moves through progress loading.
3. `LoadingMainMenuState` loads `MainMenu.unity`; menu systems run through `MetaFeature`.
4. A scene change request can load `Core.unity`.
5. `GameSceneLifetimeScope` enters `CoreEnterState`, which scans scene `Crossroad` and `Road` objects and creates ECS graph entities.
6. `CoreLoopState` runs the main Entitas features each frame and runs movement systems during fixed update.
7. Path requests are processed into graph path segments, attached to movers, consumed by movement systems, and mirrored into path visuals.

## Main Systems

- `CoreFeature` is the main gameplay feature group. It combines input, view binding, UI, selection, crew, destination point, pathfinding, roads, logging, and other core systems.
- `PathfindingFeature` handles path request enrichment, shortest path calculation, path assignment, path visual creation, and visual updates.
- `MovementFeature` moves road-bound entities along calculated graph segments and synchronizes transform position and rotation.
- `RoadsFeature` converts clicked or selected ground positions into destination requests on the nearest road.
- `MetaFeature` handles meta-level systems such as scene change requests.
- `Assets/GameFIles/Code/Generated` contains Entitas-generated contexts, entities, matchers, component APIs, and indexes.

## Pathfinding Flow

The graph is authored in the Unity scene:

- `Crossroad` implements `IGraphNode` and provides a node id and world position.
- `Road` implements `IGraphEdge` and provides edge id, source node, target node, weight, and spline data.

At core scene startup, `CoreEnterState` creates ECS entities from those scene objects:

- graph nodes receive `GraphNode` and `GraphNodeID`;
- graph edges receive `GraphEdge`, `GraphEdgeID`, `GraphEdgeFromID`, `GraphEdgeToID`, and `GraphEdgeWeight`.

Movement starts with request entities:

- `MoveRoadMoverRequest` describes the destination edge and weight for a road mover.
- `CreatePathCalculationForRoadMoverByRequestSystem` converts movement requests into `CalculatePathRequest` entities with start and end graph positions.
- `CreatePathForRoadMoverByRequestSystem` calculates the shortest path using Dijkstra's algorithm and creates a `GraphPath` entity with `GraphPathSegments`.
- `AddPathToRoadMoverSystem` attaches the calculated `GraphPathSegments` to the matching road mover.
- `UpdateRoadMoverPositionOnGraphSystem` advances the mover along the current segment using speed and in-game delta time.

Path visualization follows the same ECS result:

- `CreatePathVisualByRequestSystem` creates a path visual entity for a mover.
- `AddPathToPathVisualSystem` copies calculated path segments to the visual entity.
- `BuildPathViewPointsSystem` builds spline points for the full path.
- `UpdatePathViewPointsSystem` keeps the displayed path in sync as the mover progresses.

## Project Structure

- `Assets/GameFIles/Code/Core` contains the main gameplay features, components, systems, road graph logic, movement, selection, crew, destination points, and pathfinding.
- `Assets/GameFIles/Code/Infrastructure` contains bootstrapping, dependency injection setup, state machine infrastructure, scene loading, asset loading, logging, and view binding.
- `Assets/GameFIles/Code/Generated` contains Entitas-generated code. This code is part of the ECS workflow and should generally be reviewed separately from handwritten gameplay logic.
- `Assets/GameFIles/Code/Meta` contains meta-level systems such as scene transitions and simulation/progress actualization.
- `Assets/GameFIles/Code/Progress` contains progress data, save/load services, and snapshot helpers.
- `Assets/Entitas` contains the vendored Entitas framework and related tooling.

## Notes For Reviewers

The most relevant handwritten code for the pathfinding sample is in:

- `Assets/GameFIles/Code/Core/Pathfinding`
- `Assets/GameFIles/Code/Core/Features/Movement`
- `Assets/GameFIles/Code/Core/Roads`
- `Assets/GameFIles/Code/Infrastructure/States/GameStates`

Generated Entitas files live under `Assets/GameFIles/Code/Generated`. They provide the strongly typed API used by systems, including `GameContext`, `MetaContext`, `InputContext`, matchers, component accessors, and entity indexes.

## How To Open

Open the repository with Unity `6000.4.7f1`. Start from `Assets/GameFIles/Scenes/Boot.unity` to run the full bootstrap and scene-loading flow.
