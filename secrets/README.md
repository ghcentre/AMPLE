# Secrets store

Use this directory to place secrets such as private keys, etc.
Never commit or push the contents of this directory to the repository.

## NuGet Repository Keys

Create a `nuget-repository-keys.txt` file in this directory to store
authentication information for nuget repositories that support
_API key_ auth, e.g.:

```
# this is a comment
https://some.repository.com/:ApiKey0001
https://another.repository.com/:ApiKey002
```