import './HomePage.css'

function HomePage(){
    const modules = [1,2,3,4,5,6,7,8,9]
return(
    <section className="dashboard">
        <section className="module-journey">
            <div className="module-header">
                <h2>Module Journey</h2>
            </div>

            <div className="modules">
                {modules.map((index) => (
                    <a key={index} href={`/modules/${index}`} className="module-card">
                    <span className="module-number">{index}</span>
                    <i className="bi bi-code-slash"></i>
                    <p>Module</p>
                </a>
                ))}

                {/*@{
                    int moduleNumber = 1;
                }

                @foreach (var module in Model.Modules)
                {
                    <a asp-controller="Module" asp-action="Details" asp-route-id="@module.Id" className="module-card">
                

                        <span className="module-number">@moduleNumber</span>
                        <i className="bi bi-code-slash"></i>
                        <p>Module</p>
                    </a>

                    moduleNumber++;
                } */}
            
            </div>

            <div className="module-picture">
                <img src="/images/module-wolf.png" alt="Picture of wolf and a castle" />
            </div>
        </section>

        <section className="dashboard-top-row">
                <section className="pet-main-page">

                <img src="/images/Wolf.png" className="pet-image"alt="Students Pet" />
                    <h2>Terry the Fox</h2>
                    <p className="pet-weight">Weight: 10.0 kg</p>
                    <p className="feed-cost">
                    <i className="bi bi-coin"></i>
                        Costs 10 coins
                    </p>
                    <button type="submit" className="all-buttons">
                        Feed Terry
                    </button>
                    
                {/*
                @if (TempData["FeedError"] is string feedError)
                {
                    <p role="alert">@feedError</p>
                }

                @if (Model.CurrentPet != null)
                {
                    <img src="/images/@(Model.CurrentPet.PetType).png" className="pet-image"alt="Students Pet" />
                    <h2>@Model.CurrentPet.Name the @Model.CurrentPet.PetType</h2>
                    <p className="pet-weight">Weight: @((Model.CurrentPet.WeightGrams / 1000.0).ToString("F1")) kg</p>
                    <p className="feed-cost">
                    <i className="bi bi-coin"></i>
                        Costs 10 coins
                    </p>
                    <form asp-controller="Pet"
                        asp-action="FeedPet"
                        asp-route-petId="@Model.CurrentPet.Id"
                        method="post">
                        <button type="submit" className="all-buttons">
                            Feed @Model.CurrentPet.Name
                        </button>
                    </form>
                }
                else
                {
                    <h2>You don't have a pet yet!</h2>
                    <a asp-controller="Pet"
                    asp-action="Create"
                    className="all-buttons">
                    Create Pet</a>
                } */}
            </section> 
            <section className="leaderboard-dashboard">
                <h2>Leaderboard</h2>
                <div className="leaderboard-row">
                        <span className="rank">1</span>
                        <span className="pet-name">Kevin</span>
                        <span className="pet-weight-rank">500 kg</span>
                    </div> 
                <div className="leaderboard-row">
                        <span className="rank">2</span>
                        <span className="pet-name">Stuart</span>
                        <span className="pet-weight-rank">500 kg</span>
                    </div> 
                <div className="leaderboard-row">
                        <span className="rank">3</span>
                        <span className="pet-name">Bob</span>
                        <span className="pet-weight-rank">500 kg</span>
                    </div> 
                <div className="leaderboard-row">
                        <span className="rank">4</span>
                        <span className="pet-name">Otto</span>
                        <span className="pet-weight-rank">500 kg</span>
                    </div> 
                <div className="leaderboard-row">
                        <span className="rank">5</span>
                        <span className="pet-name">Mel</span>
                        <span className="pet-weight-rank">500 kg</span>
                    </div> 
                
                {/*
                @{
                    int rank = 1;
                }

                @foreach (var pet in Model.TopPets)
                {
                    <div className="leaderboard-row">
                        <span className="rank">@rank.</span>
                        <span className="pet-name">@pet.Name</span>
                        <span className="pet-weight-rank">@((pet.WeightGrams / 1000.0).ToString("F1")) kg</span>
                    </div> 
                rank++;
            } */}
                <a asp-controller="Leaderboard" asp-action="Index" className="all-buttons">View more...</a>
            </section>    
        </section>
        <section className="dashboard-bottom-row">
            
            <section className="daily-quests-dashboard">
                <h2>Daily Quests</h2>
                <div className="quest-item">
                <img src="images/quest-1.webp" className="quest-picture" alt="quest-picture"/>
                    <div className="quest-info">
                        <p className="quest-title">First steps!</p>
                        <p>Took your first steps!</p>
                        <p className="quest-progress">1 / 5 done</p>
                    </div>
                    <span className="quest-reward">+10
                        <i className="bi bi-coin"></i>
                    </span>
                </div>
                <div className="quest-item">
                <img src="images/quest-2.webp" className="quest-picture" alt="quest-picture"/>
                    <div className="quest-info">
                        <p className="quest-title">Last steps!</p>
                        <p>Kill your pet</p>
                        <p className="quest-progress">Do it</p>
                    </div>
                    <span className="quest-reward">+5000
                        <i className="bi bi-coin"></i>
                    </span>
                </div>
            
            
            
            {/*
            @foreach (var uq in Model.UserQuests)
            {
                var quest = uq.DailyQuest.Quest;
                var dq = uq.DailyQuest;
                <div className="quest-item">
                <img src="@quest.IconUrl" className="quest-picture" alt="quest-picture"/>
                    @if (uq.CompletedAt == null)
                    {
                    <div className="quest-info">
                        <p className="quest-title">@quest.Name</p>
                        <p>@quest.Description</p>
                        <p className="quest-progress">@uq.Progress / @quest.TargetValue done</p>
                    </div>
                    <span className="quest-reward">+@uq.DailyQuest.Quest.CoinsGranted
                        <i className="bi bi-coin"></i>
                    </span>
                    }
                    else if (uq.CompletedAt != null && uq.ClaimedAt == null)
                    {
                    <div className="quest-info">
                        <p className="quest-title">@quest.Name</p>
                        <p>@quest.Description</p>
                        <p className="quest-progress">Completed!</p>
                    </div>
                    <form asp-controller="Home" asp-action="ClaimQuest" method="post">
                    <input type="hidden" name="userQuestId" value="@uq.Id" />
                    <button type="submit" className="quest-reward">Claim @uq.DailyQuest.Quest.CoinsGranted coins
                        <i className="bi bi-coin"></i>
                    </button>
                    </form>
                    }
                    else
                    {
                        <div className="quest-info">
                        <p className="quest-title">@quest.Name</p>
                        <p>@quest.Description</p>
                        <p className="quest-reward">Earned @uq.DailyQuest.Quest.CoinsGranted coins!</p>
                        </div>
                    }
                    
                </div>
            }
                */}
            </section>
            
            <section className="progress-dashboard">
            <h2>Progress in Your Journey</h2>

                    <img src="/images/progress-books.webp" className="progress-picture" alt="A picture of books" />

                    <p> 4/12 modules completed</p>
                    {/*
                    @{
                        double progressPercent = 0;
                        if (Model.TotalModules > 0)
                        {
                            progressPercent = (double)Model.CompletedModules / Model.TotalModules * 100;
                        }
                    } */}
                    <div className="player-progress">
                        <div className="progress-bar" style={{ width: '33%' }}>
                        </div>
                    </div>
                </section>
            <section className="achievements-dashboard">
                <h2>Achievements</h2>
                <div className="achievement-list">
                    <div className="achievement-card">
                        <img src="/images/achievement-1.webp"
                        className="achievement-image"
                        alt="Achievement picture" />

                        <h3>First Steps</h3>
                    </div>

                    <div className="achievement-card">
                        <img src="/images/achievement-2.webp"
                        className="achievement-image"
                        alt="Achievement picture" />

                        <h3>Study Master</h3>
                    </div>

                    <div className="achievement-card">
                        <img src="/images/achievement-3.webp"
                        className="achievement-image"
                        alt="Achievement picture" />

                        <h3>Dedicated Learner</h3>
                    </div>
                </div>

                <div className="achievement-button">
                    <a asp-controller="Achievements"
                    asp-action="Index"
                    className="all-buttons">
                    View more...</a>
                </div>
            </section>    
        </section>
    </section>
    )

};

export default HomePage;