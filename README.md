# ARdom Dash

## Requirements

### General

* Git and Git LFS
* Unity 6.2
* Unity's Android build support
* Unity's iOS build support
* Apple XCode (for iOS only)

### Unity packages

| **Package** | **Version** | **Description** |
|:------|:-|:------------|
| Apple ARKit XR Plugin | 6.2.0 | Provides native Apple ARKit integration for use with Unity's multi-platform XR API. |
| AR Foundation | 6.2.0 | Enables you to create multi-platform AR applications with Unity. |
| Google ARCore XR Plugin | 6.2.0 | Provides native Google ARCore integration for use with Unity's multi-platform XR API. |
| XR Interaction Toolkit | 3.2.1 | A high-level, component-based, interaction system for creating VR and AR experiences. |
| XR Plugin Management | 4.5.2 | Provides simple management of XR plugins. |

## Install Git and Git LFS

### Linux

Most Linux distributions include Git in their package managers.

#### Debian / Ubuntu

For Git:

```
sudo apt update
sudo apt install git -y
```

and for Git LFS:

```
curl -s https://packagecloud.io/install/repositories/github/git-lfs/script.deb.sh | sudo bash
sudo apt install git-lfs -y
```

#### Fedora

```
sudo dnf install git -y
sudo dnf install git-lfs -y
```

### Mac

```
brew install git
brew install git-lfs
```

### Windows

For Git, go to https://git-scm.com/download/win and run the installer. During setup, keep default settings unless you have specific needs.

For Git LFS, download the installer https://git-lfs.github.com/ and run it.
