import './ProfileIndex.css'
function ProfileIndex(){
    return(

<section className="profile">
    <h1>Profile</h1>

    <div className="profile-info">
        <div className="profile-first-row">
            <img src="~/images/@Model.ProfilePicture" className="player-picture" alt="Profile picture" />
            <h2>@Model.Nickname</h2>
        </div>
        
        <div className="profile-second-row">
            <div className="profile-pet">
                <h3>Pet</h3>
                <div className="profile-content">
                    <img src="/images/Wolf.png" className="profile-pet-picture" alt="User's pet" />

                    <h3>Terry the Fox</h3>
                    <p>Weight: 500 kg</p>
                    {/*@if (Model.Pet != null)
                    {
                        <img src="/images/@(Model.Pet.PetType).png" className="profile-pet-picture" alt="User's pet" />

                        <h3>@Model.Pet.Name the @Model.Pet.PetType</h3>
                        <p>Weight: @((Model.Pet.WeightGrams / 1000.0).ToString("F1")) kg</p>
                    }
                    else
                    {
                        <p>You don't have a pet yet!</p>
                        <a asp-controller="Pet" asp-action="Create">
                            <button type="submit" className="all-buttons">
                                Create Pet
                            </button>
                        </a>
                    } */}
                     
                </div>
            </div>

            <div className="profile-wallet">
                <h3>Coins</h3>
                <div className="profile-content">
                    <img src="/images/coins-sack.webp" className="profile-modules-picture" alt="Sack of coins" />
                    <p className="coins-number">30</p>
                    <p className="coins-text">COINS</p>
                </div>
            </div>

            <div className="profile-modules">
                <h3>Modules completed</h3>
                <div className="profile-content">
                    <img src="/images/progress-books.webp" className="profile-modules-picture" alt="Books" />
                    <p className="modules-completed">@completedModules/@totalModules</p>

                    <div className="profile-progress">
                        <div className="profile-progress-bar" style={{width: 50}}></div>
                    </div>
                </div>
            </div>
        </div>
        </div>
    </section>
    )
};

export default ProfileIndex;

