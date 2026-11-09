using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.ViewModels;
using BasicStudyPet.Models;
using BasicStudyPet.DAL.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace BasicStudyPet.Controllers;

    [Authorize]
    public class LeaderboardController : Controller
    {
        private readonly ILeaderboardRepository _leaderboardRepository;
        public LeaderboardController(ILeaderboardRepository leaderboardRepository)
        {
            _leaderboardRepository = leaderboardRepository;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            if (page < 1)
            {
                page = 1;
            }

            int pageSize = 8;


            int totalPets = await _leaderboardRepository.CountStudentPetsAsync() ?? 0;
            var pets = await _leaderboardRepository.GetStudentPetsPageAsync(page, pageSize) ?? new List<Pet>();

            var model = new LeaderboardViewModel
            {
                Pets = pets,
                CurrentPage = page,
                HasNextPage = totalPets > page * pageSize,
                TotalPages = (int)Math.Ceiling((double)totalPets / pageSize)
            };

            return View(model);
        }
    }