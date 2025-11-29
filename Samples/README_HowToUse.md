# SGGame.Common.UI - Samples and How to use

This folder contains sample GameObjects and a quick guide to use the SGGame Common UI components.

Quick start
- Open the `SGG/Quick UI Editor` from the menu.
- Use "Advanced UI -> Add Table/Tab Group/Card/Dialog" to create sample components in the current scene.
- If you enabled "Use TextMeshPro for SG components" in the editor settings, TMP will be used when available.

Components
- Table: has `Content` and a `RowTemplate` child. Use `Table.Populate(List<string>)` in runtime to populate rows.
- Tab Group: contains `Tabs` and `Contents`. Tab items are `TabItem` components wired to `TabGroup`.
- Carousel: a `Viewport` + `Content` structure; set child items under Content.

TransitionManager
- Attach `TransitionManager` to a persistent UI GameObject and call `Play(TransitionType, duration, onComplete)` to play transitions.

Samples
- Use the Quick UI Editor to create scene objects as starting points. You can convert them to prefabs for reuse.
