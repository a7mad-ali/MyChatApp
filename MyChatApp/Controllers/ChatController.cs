using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph; // This is fine
using MyChatApp.Models;
using OpenAI;
using OpenAI.Chat; // This is fine
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
// Using the alias to prevent future conflicts
using OpenAIDotNet = OpenAI.OpenAIClient;

namespace MyChatApp.Controllers
{
    public class ChatController : Controller
    {
        private readonly OpenAIDotNet _openAIClient;
        private const string SessionKey = "ChatHistory";

        public ChatController(OpenAIDotNet openAIClient)
        {
            _openAIClient = openAIClient;
        }

        public IActionResult Index()
        {
            var viewModel = new ChatViewModel
            {
                Messages = GetChatHistory()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(ChatViewModel viewModel)
        {
            var chatHistory = GetChatHistory();

            if (!string.IsNullOrEmpty(viewModel.CurrentMessage))
            {
                // 1. Add User's message to history
                chatHistory.Add(new ChatMessageModel { Role = "User", Content = viewModel.CurrentMessage });

                // 2. Prepare the request for OpenAI
                var openAiMessages = chatHistory.Select(msg =>
                {
                    return new OpenAI.Chat.Message(
                        msg.Role.Equals("User", StringComparison.OrdinalIgnoreCase) ? Role.User : Role.Assistant,
                        msg.Content
                    );
                }).ToList();

                // *** THIS IS THE CORRECTED LINE ***
                var chatRequest = new ChatRequest(openAiMessages, model: "gpt-4o-mini");

                try
                {
                    // 3. Call the API (using .ChatEndpoint for your library version)
                    var response = await _openAIClient.ChatEndpoint.GetCompletionAsync(chatRequest);

                    var assistantResponse = response.FirstChoice.Message.Content;

                    // 4. Add Assistant's response to history
                    chatHistory.Add(new ChatMessageModel { Role = "Assistant", Content = assistantResponse });
                }
                catch (Exception ex)
                {
                    // This will now catch API key errors or other problems
                    chatHistory.Add(new ChatMessageModel { Role = "Assistant", Content = $"Error: {ex.Message}" });
                }

                // 5. Save the updated history back to the session
                SaveChatHistory(chatHistory);
            }

            // 6. Reload the page
            viewModel.Messages = chatHistory;
            viewModel.CurrentMessage = string.Empty;
            return View("Index", viewModel);
        }

        // --- Helper Methods for Session ---

        private List<ChatMessageModel> GetChatHistory()
        {
            var historyJson = HttpContext.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(historyJson))
            {
                return new List<ChatMessageModel>();
            }
            return JsonSerializer.Deserialize<List<ChatMessageModel>>(historyJson) ?? new List<ChatMessageModel>();
        }

        private void SaveChatHistory(List<ChatMessageModel> history)
        {
            var historyJson = JsonSerializer.Serialize(history);
            HttpContext.Session.SetString(SessionKey, historyJson);
        }
    }
}