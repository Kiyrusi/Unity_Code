# Versioning and Git tags

Examples of immutable release tags:

| Channel | Tag | Meaning |
|---|---|---|
| Stable | `v1.0.0` | Tested release |
| Experimental | `v1.1.0-exp.1` | Early feature build |
| Experimental | `v1.1.0-exp.2` | Next experimental iteration |
| Beta | `v1.1.0-beta.1` | Feature-complete test build |
| Stable | `v1.1.0` | Final release |

Create and push a tag:

```bash
git tag v1.1.0-exp.1
git push origin v1.1.0-exp.1
```

Install that exact tag in Unity using:

```text
https://github.com/USERNAME/MyLibrary.git#v1.1.0-exp.1
```

To switch back to stable, use:

```text
https://github.com/USERNAME/MyLibrary.git#v1.0.0
```

The `package.json` version should match the release being tagged. Before tagging a release, update its `version` field and commit the change. For example, set it to `1.1.0-exp.1` before creating `v1.1.0-exp.1`.
