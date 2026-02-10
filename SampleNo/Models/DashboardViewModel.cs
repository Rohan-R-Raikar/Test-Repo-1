namespace SampleNo.Models
{
    public class DashboardViewModel
    {
        public string CurrentUserId { get; set; }

        public List<PostViewModel> FollowedUserPost { get; set; } = new();
        public List<StoryViewModel> FollowedUserStory { get; set; } = new();
        public List<UserSearchViewModel> SearchedUsers { get; set; } = new();

        public Dictionary<string, List<StoryViewModel>> FollowedUserStoriesGrouped { get; set; }
            = new Dictionary<string, List<StoryViewModel>>();
    }
}
