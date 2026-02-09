using Hangfire.MemoryStorage.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SampleNo.Entity;
using SampleNo.Models;
using SampleNo.Services.IServices;
using System.Security.Claims;

namespace SampleNo.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IFollowService _followService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IPostService _postService;
        private readonly IStoryService _storyService;
        private readonly ILikeService _likeService;
        private readonly ILogger<DashboardController> _logger;
        private readonly IWebHostEnvironment _env;
        public ProfileController(
            ILogger<DashboardController> logger,
            IApplicationUserService userService,
            IFollowService followService,
            IPostService postService,
            IStoryService storyService,
            ILikeService likeService,
            IWebHostEnvironment env)
        {
            _applicationUserService = userService;
            _followService = followService;
            _postService = postService;
            _storyService = storyService;
            _likeService = likeService;
            _logger = logger;
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> EditProfileImage(ProfileImageViewModel model, bool DeleteImage = false)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out Guid userId))
                return BadRequest("Invalid user ID.");

            var userDto = await _applicationUserService.GetByIdAsync(userId);

            string? filePath = null;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/profile");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ImageFile.FileName)}";
                filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }
            }

            var updateUserDto = new UpdateUserDto
            {
                Id = userDto.Id,
                ProfileImageUrl = DeleteImage ? null : filePath != null ? $"/uploads/profile/{Path.GetFileName(filePath)}" : userDto.ProfileImageUrl
            };

            await _applicationUserService.UpdateUserAsync(updateUserDto);

            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdString, out Guid userId))
                return BadRequest();

            var userDto = await _applicationUserService.GetByIdAsync(userId);

            var model = new ProfileImageViewModel
            {
                ExistingImageUrl = userDto.ProfileImageUrl
            };

            return View(model);
        }


        public async Task<IActionResult> MyStories()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Index");
            var stories = await _storyService.GetStoryByUserIdAsync(userId);
            return View(stories);
        }

        public async Task<IActionResult> MyPosts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var posts = await _postService.GetPostByUserIdAsync(userId);
            return View(posts);
        }
        [HttpGet]
        public IActionResult AddPost()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddStory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPost(PostDto postDto, IFormFile? mediaFile)
        {
            try
            {
                    postDto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (postDto.UserId == null) return RedirectToAction("Index");

                    if (mediaFile != null && mediaFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/posts");
                        Directory.CreateDirectory(uploadsFolder);

                        var extension = Path.GetExtension(mediaFile.FileName).ToLower();
                        var fileName = $"{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        if (IsImage(extension))
                        {
                            postDto.MediaType = MediaType.Image;
                        }
                        else if (IsVideo(extension))
                        {
                            postDto.MediaType = MediaType.Video;
                            postDto.ThumbnailUrl = null; // optional: generate later
                        }
                        else
                        {
                            ModelState.AddModelError("", "Unsupported media format.");
                            return View(postDto);
                        }

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await mediaFile.CopyToAsync(stream);
                        }

                        //postDto.MediaUrl = $"/uploads/posts/{fileName}";
                        postDto.MediaUrl = Url.Content($"~/uploads/posts/{fileName}");

                }
                else
                    {
                        postDto.MediaType = MediaType.None;
                    }

                    await _postService.AddPostAsync(postDto);
                    return RedirectToAction("Index");
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }

            [HttpPost]
        public async Task<IActionResult> AddStory(StoryDto storyDto, IFormFile? mediaFile)
        {
            try
            {
                    storyDto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if(storyDto.UserId == null) return RedirectToAction("Index");

                    if (mediaFile != null && mediaFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/stories");
                        Directory.CreateDirectory(uploadsFolder);

                        var extension = Path.GetExtension(mediaFile.FileName).ToLower();
                        var fileName = $"{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        if (IsImage(extension))
                        {
                            storyDto.MediaType = MediaType.Image;
                        }
                        else if (IsVideo(extension))
                        {
                            storyDto.MediaType = MediaType.Video;
                            storyDto.ThumbnailUrl = null;
                        }
                        else
                        {
                            ModelState.AddModelError("", "Invalid media type.");
                            return View(storyDto);
                        }

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await mediaFile.CopyToAsync(stream);
                        }

                        //storyDto.MediaUrl = $"/uploads/stories/{fileName}";
                        storyDto.MediaUrl = Url.Content($"~/uploads/stories/{fileName}");
                }
                else
                    {
                        storyDto.MediaType = MediaType.None;
                    }

                    storyDto.ExpireAt = DateTime.UtcNow.AddHours(24);
                    await _storyService.AddStoryAsync(storyDto);
                    return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePostInline(int id, string title, string description, string status)
        {
            try
            {
                    var post = await _postService.GetPostByIdAsync(id);
                    if (post == null) return NotFound();

                    post.Title = title;
                    post.Description = description;
                    post.Status = Enum.Parse<ContentStatus>(status);

                    await _postService.UpdatePostAsync(post);
                    return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            try
            {
                await _postService.DeletePostAsync(id);
                return RedirectToAction("MyPosts");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }


        [HttpPost]
        public async Task<IActionResult> UpdateStoryInline(StoryDto storyDto)
        {
            try
            {
                    storyDto.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (storyDto.UserId == null) return RedirectToAction("Index");
                    await _storyService.UpdateStoryAsync(storyDto);
                    return RedirectToAction("MyStories");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStory(int id)
        {
            try {

                    await _storyService.DeleteStoryAsync(id);
                    return RedirectToAction("MyStories");
                }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error at Controller");
                return View();
            }
        }

        private bool IsImage(string extension)
        {
            return extension is ".jpg" or ".jpeg" or ".png" or ".webp";
        }

        private bool IsVideo(string extension)
        {
            return extension is ".mp4" or ".mov" or ".webm";
        }
    }
}
