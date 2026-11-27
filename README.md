<div align="center">

# 💬 EduVerse Chat

**A real-time workspace for study groups: a live chat beside a shared board.**

![.NET](https://img.shields.io/badge/.NET-10-0c0702?style=for-the-badge&logo=dotnet&logoColor=ffb000)
![SignalR](https://img.shields.io/badge/SignalR-realtime-0c0702?style=for-the-badge&logoColor=ffb000)
![SQLite](https://img.shields.io/badge/SQLite-EF_Core-0c0702?style=for-the-badge&logo=sqlite&logoColor=ffb000)

</div>

```text
~$ ./eduverse-chat --join ABC123
[ ok ] connected to /chathub
[ ok ] workspace "Algorithms Study Group" · 4 online
ayse is typing…
```

## ✨ Features
- **Workspaces:** create one, then invite friends with a short invite code.
- **Live chat:** built on SignalR, with join/leave events, a typing indicator and paged message history.
- **Board:** headings with cards under them, a small kanban you can create, edit and delete without reloading the page.
- **Accounts:** register and log in, with passwords hashed using BCrypt.

## 🧱 How it works
```text
Hubs/ChatHub.cs           JoinWorkspace · LeaveWorkspace · SendMessage · SendTyping
Controllers/
  WorkspaceController     list · create · board · join by code · invite
  HeadingController       board columns (JSON API)
  CardController          board cards   (JSON API)
  ChatController          message history, paged
  AccountController       register · login · logout
Data/AppDbContext.cs      EF Core + SQLite (collabboard.db)
```

## 🚀 Run it
```bash
cd EduVerseChat
dotnet run
```
You need the **.NET 10 SDK**. The SQLite database is created on first run, and there are no keys to set up.

Open two browsers, join the same workspace and chat with yourself to see it working.

<div align="center"><sub>part of <a href="https://github.com/hayrettinES">hayrettinOS</a></sub></div>
