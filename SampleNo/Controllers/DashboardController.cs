using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using SampleNo.Entity;
using SampleNo.Models;
using SampleNo.Services.IServices;
using System.Linq;
using System.Security.Claims;

namespace SampleNo.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IFollowService _followService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IPostService _postService;
        private readonly IStoryService _storyService;
        private readonly ILikeService _likeService;
        private readonly ILogger<DashboardController> _logger;
        private readonly IMessageService _messageService;
        public DashboardController(
            ILogger<DashboardController> logger,
            IApplicationUserService userService,
            IFollowService followService,
            IPostService postService,
            IStoryService storyService,
            IMessageService messageService,
        ILikeService likeService)
        {
            _applicationUserService = userService;
            _followService = followService;
            _postService = postService;
            _storyService = storyService;
            _likeService = likeService;
            _logger = logger;
            _messageService = messageService;
        }

        [HttpGet]
        public async Task<IActionResult> Chat(string targetUserId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

            var isFollowing = await _followService.IsfollowUserAsync(currentUserId, targetUserId);
            if (!isFollowing) return Forbid();

            var messages = await _messageService.GetConversationAsync(currentUserId, targetUserId);

            var result = messages.Select(m => new {
                senderId = m.SenderId,
                receiverId = m.ReceiverId,
                text = m.Text,
                sentAt = m.SentAt
            });

            return Json(result);

        }

        [HttpGet]
        public async Task<IActionResult> FollowingForChat()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            // 1. Get all followings
            var followings = await _followService.GetFollowingAsync(currentUserId);

            if (followings == null || !followings.Any())
                return Json(new List<object>());

            // 2. Get all followee IDs
            var followeeIds = followings.Select(f => f.FolloweeId).ToList();

            // 3. Fetch all followees in one go
            var followeeUsers = await _applicationUserService.GetAllUserAsync(); // get all users
            var followeeMap = followeeUsers
                .Where(u => followeeIds.Contains(u.Id.ToString()))
                .ToDictionary(u => u.Id.ToString());

            // 4. Map only needed info
            var users = followings.Select(f =>
            {
                var user = followeeMap[f.FolloweeId];
                return new
                {
                    userId = user.Id,
                    userName = user.Email
                };
            }).ToList();

            return Json(users);
        }



        public async Task<IActionResult> Index(string searchTerm = "")
        {
            try
            {
                _logger.LogInformation("Loading Dashboard");
                var currrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (currrentUserId == null) return NotFound();

                var followings = await _followService.GetFollowingAsync(currrentUserId);
                var followedUserIds = followings.Select(f => f.FolloweeId).ToList();

                var allPosts = new List<PostViewModel>();
                foreach (var userId in followedUserIds)
                {
                    var posts = await _postService.GetPostByUserIdAsync(userId.ToString());
                    if (posts != null)
                    {
                        foreach (var post in posts)
                        {
                            allPosts.Add(new PostViewModel
                            {
                                PostId = post.Id,
                                PostTitle = post.Title,
                                PostBody = post.Description,
                                UserId = post.UserId,
                                UserName = post.UserId,
                                Status = post.Status,
                                Comment = post.Comment,
                                IsCommentEnabled = post.IsCommentEnabled,
                                IsShareable = post.IsShareable,
                                IsFollowing = true,
                                LikeCount = await _likeService.CountLikesAsync(post.Id.ToString(), LikeTargetType.Post),
                                IsLikedByCurrentUser = await _likeService.IsLikedAsync(currrentUserId, post.Id.ToString(), LikeTargetType.Post),
                                MediaUrl = post.MediaUrl,
                                MediaType = post.MediaType,
                                ThumbnailUrl = post.ThumbnailUrl
                            });
                        }
                    }
                    
                }

                var allStories = new List<StoryViewModel>();
                var allUserss = await _applicationUserService.GetAllUserAsync();

                foreach (var userId in followedUserIds)
                {
                    var stories = await _storyService.GetStoryByUserIdAsyncNOTEXPIRED(userId);
                    if (stories != null)
                    {
                        var user = allUserss.FirstOrDefault(u => u.Id.ToString() == userId.ToString());
                        var userName = user?.Email ?? "Unknown";

                        foreach (var story in stories)
                        {
                            allStories.Add(new StoryViewModel
                            {
                                StoryId = story.Id,
                                StoryTitle = story.Title,
                                StoryBody = story.Description,
                                UserId = story.UserId,
                                UserName = userName,
                                Status = story.Status,
                                ExpiresAt = story.ExpireAt ?? DateTime.UtcNow,
                                IsFollowing = true,
                                LikeCount = await _likeService.CountLikesAsync(story.Id.ToString(), LikeTargetType.Story),
                                IsLikedByCurrentUser = await _likeService.IsLikedAsync(currrentUserId, story.Id.ToString(), LikeTargetType.Story),
                                MediaUrl = story.MediaUrl,
                                MediaType = story.MediaType,
                                ThumbnailUrl = story.ThumbnailUrl
                            });
                        }
                    }
                }

                var groupedStories = allStories
                    .GroupBy(s => s.UserId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                List<UserSearchViewModel> searchedUsers = new();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var allUsers = await _applicationUserService.GetAllUserAsync();

                    searchedUsers = allUsers
                                    .Where(u => u.Id.ToString() != currrentUserId &&             // Exclude the current user
                                                !string.IsNullOrWhiteSpace(u.Email) &&            // Exclude users with null or whitespace emails
                                                u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) // Search by email using the searchTerm
                                    .Select(u => new UserSearchViewModel
                                    {
                                        UserId = u.Id.ToString(),
                                        Email = u.Email,                                        // Only include users with valid emails
                                        IsFollowing = followedUserIds.Contains(u.Id.ToString())  // Check if the current user is following this user
                                    })
                                    .ToList();
                }



                var dashboard = new DashboardViewModel
                {
                    CurrentUserId = currrentUserId,
                    FollowedUserPost = allPosts,
                    FollowedUserStory = allStories,
                    FollowedUserStoriesGrouped = groupedStories,
                    SearchedUsers = searchedUsers
                };

                return View(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Dashboard");
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFollow(string targetUserId)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (currentUserId == null || targetUserId == currentUserId) return BadRequest();

                var isFollowing = await _followService.IsfollowUserAsync(currentUserId, targetUserId);

                if (isFollowing)
                    await _followService.UnfollowUserAsync(currentUserId, targetUserId);
                else
                    await _followService.FollowUserAsync(currentUserId, targetUserId);

                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex,"Error Occured at Controller");
                return View();
            }            
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLike(string targetId, LikeTargetType targetType)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(targetId))
                    return BadRequest();

                var isLiked = await _likeService.IsLikedAsync(currentUserId, targetId, targetType);

                if (isLiked)
                    await _likeService.RemoveLikeAsync(currentUserId, targetId, targetType);
                else
                {
                    var likeDto = new LikeDto
                    {
                        UserId = currentUserId,
                        TargetId = targetId,
                        TargetType = targetType
                    };
                    await _likeService.AddLikeAsync(likeDto);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }
    }
}
