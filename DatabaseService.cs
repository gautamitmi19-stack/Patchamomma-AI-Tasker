using SQLite;
using PatchamommaApp.Models;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PatchamommaApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _db;

        // Initializes the SQL database on the local device
        public async Task Init()
        {
            if (_db != null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tasks.db");
            _db = new SQLiteAsyncConnection(dbPath);

            // Creates the SQL table based on our Model
            await _db.CreateTableAsync<TaskItem>();
        }

        // Reads all tasks from the database
        public async Task<List<TaskItem>> GetTasksAsync()
        {
            await Init();
            return await _db.Table<TaskItem>().ToListAsync();
        }

        // Inserts a new task into the database
        public async Task AddTaskAsync(TaskItem task)
        {
            await Init();
            await _db.InsertAsync(task);
        }
    }
}