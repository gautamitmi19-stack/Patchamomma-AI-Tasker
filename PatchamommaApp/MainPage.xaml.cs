using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using PatchamommaApp.Models;
using PatchamommaApp.Services;

namespace PatchamommaApp
{
    public partial class MainPage : ContentPage
    {
        private DatabaseService _dbService;

        // PASTE THE KEY YOU JUST COPIED RIGHT HERE:
        private const string GeminiApiKey = "YOUR_API_KEY_HERE";

        public MainPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadTasks();
        }

        private async void LoadTasks()
        {
            var tasks = await _dbService.GetTasksAsync();
            TasksListView.ItemsSource = null; // This forces the screen to clear itself
            TasksListView.ItemsSource = tasks; // This draws the fresh, updated list
        }

        private async void OnAddTaskClicked(object sender, EventArgs e)
        {
            string rawInput = TaskInput.Text;

            if (string.IsNullOrWhiteSpace(rawInput)) return;

            // 1. Show the user we are thinking (Optional UI polish)
            TaskInput.Placeholder = "AI is processing...";
            TaskInput.Text = string.Empty;

            // 2. Ask Gemini to clean up the task
            string cleanTaskTitle = await CleanTaskWithAI(rawInput);

            // 3. Save the clean task to our local SQLite Database
            var newTask = new TaskItem
            {
                Title = cleanTaskTitle,
                IsCompleted = false
            };

            await _dbService.AddTaskAsync(newTask);

            // 4. Refresh the screen
            TaskInput.Placeholder = "What needs to be done?";
            LoadTasks();
        }

        // The method that talks directly to Gemini
        private async Task<string> CleanTaskWithAI(string userInput)
        {
            try
            {
                using var client = new HttpClient();
                string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={GeminiApiKey}";

                var payload = new
                {
                    contents = new[] {
                        new { parts = new[] { new { text = $"Extract only the core task action from this sentence. Do not include dates, tags, or extra words. Sentence: '{userInput}'" } } }
                    }
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                    var extractedText = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text").GetString();

                    return extractedText.Trim();
                }
                else
                {
                    // IF GOOGLE REJECTS IT, SHOW US WHY
                    return "API ERROR: " + response.StatusCode;
                }
            }
            catch (Exception ex)
            {
                // IF THE INTERNET FAILS, SHOW US WHY
                return "APP CRASH: " + ex.Message;
            }
        }
    }
}