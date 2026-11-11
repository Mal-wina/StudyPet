import { Outlet } from "react-router-dom"
import './Layout.css'

function Layout(){
return(
    <>
        {/*@if (SignInManager.IsSignedIn(User))*/}
        
        <div className="app-layout">

            <button className="mobile-menu" id="menuButton">
                <i className="bi bi-list"></i>
            </button>
        
            <aside className="sidebar" id="sidebar">

                <div className="sidebar-top">
                    <div className="logo">
                        <h1>StudyPet</h1>
                    </div>

                {/*@await Component.InvokeAsync("UserProfile")*/}

                <nav className="side-nav">

                        <a className="sidebar-link" asp-controller="Home" asp-action="Index">
                            <i className="bi bi-grid-fill"></i>
                            <span>Dashboard</span>
                        </a>

                        <a className="sidebar-link" asp-controller="Player" asp-action="Index">
                            <i className="bi bi-person-fill"></i>
                            <span>Profile</span>
                        </a>

                        <a className="sidebar-link" asp-controller="Pet" asp-action="Index">
                            <i className="bi bi-feather"></i>
                            <span>Pet</span>
                        </a>

                        <a className="sidebar-link" asp-controller="Leaderboard" asp-action="Index">
                            <i className="bi bi-trophy-fill"></i>
                            <span>Leaderboard</span>
                        </a>

                        <a className="sidebar-link" asp-controller="Achievements" asp-action="Index">
                            <i className="bi bi-award-fill"></i>
                            <span>Achievements</span>
                        </a>

                        {/*@await Component.InvokeAsync("Streak")*/}
                        
                        {/*Change to NavLink */}
                        <form asp-controller="Account" asp-action="Logout" method="post" className="logout">
                            <button type="submit" className="logout-button">
                                <i className="bi bi-box-arrow-right"></i>
                                <span>Logout</span>
                            </button>
                        </form>
                    </nav>
                </div>
            
            
            </aside>

        
            <main>
            {/*<main role="main" className="page-content @(isPetPage ? "no-padding" : "")"> */}
                <Outlet />
            </main>
        </div>
        
        {/*else
            {
                @RenderBody()
            }*/} 
        <script src="~/lib/jquery/dist/jquery.min.js"></script>
        <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
        <script src="~/lib/jquery-validation/jquery.validate.min.js" defer></script>
        <script src="~/lib/jquery-validation-unobtrusive/jquery.validate.unobtrusive.min.js" defer></script>
        <script src="~/js/site.js" asp-append-version="true"></script>
        {/*@await RenderSectionAsync("Scripts", required: false)*/}
    </>
)
};
export default Layout;

