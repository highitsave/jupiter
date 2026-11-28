# Jupiter

A Unity project for the fictional 2011 Jupiter Incident story.

## Unity version

Use **Unity 6.0 LTS, `6000.0.23f1`**. Install the WebGL Build Support module in Unity Hub if you intend to build for WebGL.

## Packages

The project uses these packages from `Packages/manifest.json`:

- `com.unity.inputsystem` — `1.11.2`
- `com.unity.render-pipelines.universal` — `17.0.3`
- `com.unity.textmeshpro` — `3.2.0`
- `com.unity.xr.interaction.toolkit` — `3.0.7`
- `com.unity.xr.openxr` — `1.14.3`
- `com.unity.xr.management` — `4.5.0`

## Open and run the project

1. Clone or download this repository.
2. In Unity Hub choose **Add → Add project from disk** and select the repository root (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
3. Select Unity `6000.0.23f1`, open the project, and wait for package resolution and asset import to finish.
4. Open a scene from `Assets/Scenes` and press **Play**. If scenes have not yet been generated, use the editor's scene scaffold tool when available or open the authored scene assets.

## Build and run a WebGL player

1. In Unity Hub, install **WebGL Build Support** for Unity `6000.0.23f1`.
2. Open the project, then use **Jupiter → Build WebGL** if the editor build menu script is present. Otherwise open **File → Build Profiles**, choose **Web**, add the desired enabled scenes, and build to a folder such as `Builds/WebGL`.
3. Serve the build directory over HTTP; Unity WebGL output should not be opened directly from a `file://` URL. For example:

   ```sh
   python -m http.server 8080 --directory Builds/WebGL
   ```

4. Open `http://localhost:8080/` in a browser. Check the Unity Build Report and Console for build errors.

## Browser fallback

The `web/` folder contains a standalone browser fallback. To run it locally, serve it over HTTP:

```sh
python -m http.server 8080 --directory web
```

Then open `http://localhost:8080/`.
