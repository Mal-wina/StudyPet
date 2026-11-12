import "./AchievementsIndex.css"

function AchievementsIndex(){
    return(
        
    <section className="achievements-page">
            <div className="achievements-top">
                    <h1>Achievements</h1>
            </div>

            <div className="achievement-controls">
                    <form asp-action="Index" method="get">
                            <input name="searchString" type="text" className="achievement-search"
                                placeholder="Search achievements..." />
                            <div className="achievement-filters">
                                    <button className="filter-button" name="status" value="">All</button>
                                    <button className="filter-button" name="status" value="Unlocked">Unlocked</button>
                                    <button className="filter-button" name="status" value="Locked">Locked</button>
                                    <button className="filter-button" name="achievementTypes" value="Pet">Pet</button>
                                    <button className="filter-button" name="achievementTypes" value="StreakDays">Streak</button>
                                    <button className="filter-button" name="achievementTypes" value="Coins">Coins</button>
                                    <button className="filter-button" name="achievementTypes" value="QuestsClaimed">Daily
                                            Quests</button>
                                            <button className="filter-button" name="achievementTypes"
                                                    value="ModulesCompleted">Modules</button>
                                    
                            </div>
                            </form>
                            <div className="achievements-summary">
                                    <p>5 / 100 unlocked</p>
                            </div>
                    </div>

                    <div className="achievement-grid">
                            {/*@foreach (var item in Model)
                            {
                                    <div className="achievments-card">
                                            <img src="@item.Achievement.ImgUrl" className="achievment-image" alt="First Steps achievment" />
                                            <h2>@item.Achievement.Name</h2>
                                            <p>@item.Achievement.Description</p>
                                            <span className="achievement-status">@(item.IsUnlocked ? "Unlocked" : "Locked")</span>
                                    </div>
                            } */}
                    <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>

            <div className="achievements-card">
                    <img src="/images/achievement-1.webp"
                    className="achievement-image"
                    alt="First Steps achievement" />
                    <h2>First Steps</h2>
                    <p>Create your pet</p>
                    <span className="achievement-status">Unlocked</span>
            </div>
                    </div>
    </section>
        
    )
};

export default AchievementsIndex;