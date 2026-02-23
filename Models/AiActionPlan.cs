using System.Collections.Generic;

namespace AirDesktop.Models
{
    public class AiActionPlan
    {
        public string thought { get; set; }
        public List<AiActionCommand> actions { get; set; }
        public string response_message { get; set; }
    }

    public class AiActionCommand
    {
        public string action_type { get; set; } // CREATE, UPDATE, DELETE, FOLDER, CHAT
        public string title { get; set; }
        public string content { get; set; }
        public string folder_name { get; set; }
    }
}