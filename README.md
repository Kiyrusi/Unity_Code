# MyLibrary

Reusable Unity library distributed as a Unity Package Manager (UPM) package.

## Install from Git

In Unity: **Window > Package Manager > + > Add package from Git URL...**

Stable:
```text
https://github.com/USERNAME/MyLibrary.git#v1.0.0
```

Experimental:
```text
https://github.com/USERNAME/MyLibrary.git#v1.1.0-exp.1
```

Beta:
```text
https://github.com/USERNAME/MyLibrary.git#v1.1.0-beta.1
```

Replace `USERNAME` with your Git hosting username. Push the tags to the remote repository before installing them.

## Local installation

Copy this package folder into your Unity project's `Packages` directory, or use **Add package from disk...** and select this folder's `package.json`.

## Version policy

Use Semantic Versioning with prerelease labels:

- `1.0.0`: stable release
- `1.1.0-exp.1`: experimental build
- `1.1.0-beta.1`: beta candidate
- `1.1.0`: stable release after testing

Never move or overwrite an existing release tag. Create a new tag for every published build.

## Development workflow

Suggested Git branches:
- `main`: latest stable code
- `develop`: integration and testing
- `feature/*`: individual features

Suggested release sequence:
1. Develop a feature on a feature branch.
2. Merge it into `develop`.
3. Test it and create a prerelease tag such as `v1.1.0-exp.1`.
4. When ready, publish `v1.1.0-beta.1`.
5. Merge the verified code into `main` and tag `v1.1.0`.

To return a project to stable, change its Git URL to a stable tag, for example `#v1.0.0`.

## Important

This starter package uses Unity's legacy Input Manager (`Input.GetAxis`) in the example. If your project uses only the New Input System, adapt the input-reading part.
