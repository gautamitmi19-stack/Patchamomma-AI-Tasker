# Patchamomma AI Tasker

A cross-platform productivity application designed to capture and organize tasks seamlessly. Built with a focus on speed and minimalism, this application utilizes an "Edge AI" architecture to process natural language inputs into clean, actionable tasks. 

Inspired by the clean aesthetic and functionality of task managers like Things 3, this app prioritizes a frictionless user experience from data entry to local storage.

## 🛠 Tech Stack
* **Framework:** .NET MAUI (Cross-platform support for Windows, Android, iOS)
* **Language:** C#
* **Local Database:** SQLite-net-pcl
* **AI Integration:** Google Gemini 2.5 Flash API

## 🧠 Architecture: The Edge AI Pivot
Instead of relying on a traditional serverless cloud backend (such as Google Cloud Functions) to handle AI parsing, this application utilizes a direct Edge AI integration. 

By securely calling the Gemini 2.5 API directly from the .NET MAUI client layer, the application achieves a lightning-fast, highly responsive user loop. This architectural decision minimizes cloud infrastructure latency, bypasses unnecessary server routing, and processes natural language instantly before persisting the clean data to the local SQLite database.

## 🚀 Features
* **Natural Language Processing:** Type messy, real-world thoughts and the AI extracts the core action.
* **Offline-First Storage:** All cleaned tasks are saved directly to the device using a local SQLite database, ensuring privacy and speed.
* **Cross-Platform:** Write once, deploy anywhere architecture via .NET MAUI.
