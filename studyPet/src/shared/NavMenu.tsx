import { NavLink, useLocation, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import { useAuth } from "../auth/AuthContext"
import { getPlayer } from "../profile/ProfileService";
import type { PlayerDto } from "../types/player";
import "./NavMenu.css";


function NavMenu() {

    const { user, token, logout } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const [menuOpen, setMenuOpen] = useState(false);
    const [player, setPlayer] = useState<PlayerDto | null>(null);

    // reloads after login and on every page change, so the streak will be up to date
    useEffect(() => {
        if (!token) return;

        const loadPlayer = async () => {
            try {
                const data = await getPlayer();
                setPlayer(data);
            } catch (error) {
                console.error("Could not load player:", error);
            }
        };

        loadPlayer();
    }, [token, location.key]);

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    // hiding navbar when: no user logged in or player data not loaded yet or data of previous user
    if (!user || !player || player.id !== user.sub) return null;


    return (
        <>
        <button className={`mobile-menu ${menuOpen ? "open" : ""}`}
        onClick={() => setMenuOpen(!menuOpen)}
        aria-label={menuOpen ? "Close menu" : "Open menu"}
        aria-expanded={menuOpen}
        >
            <i className="bi bi-list"></i>
        </button>

        {menuOpen && (
            <div className="mobile-overlay"
                onClick={() => setMenuOpen(false)}/> 
        )}

        <aside className={`sidebar ${menuOpen ? "open" : ""}`}>

                <div className="sidebar-top">
                    <div className="logo">
                        <h1>StudyPet</h1>
                    </div>

                <div className="profile-card">
                    <img className="profile-picture" src={`/images/${player.profilePicture}`} alt="Profile picture"/>
                 
                    <div className="profile-info">
                    <h2>{player.nickname}</h2>
                 </div>  
            </div>

                    <nav className="side-nav">

                        <NavLink to="/" className="sidebar-link">
                            <i className="bi bi-grid-fill"></i>
                            <span>Dashboard</span>
                        </NavLink>

                        <NavLink to="/profile" className="sidebar-link">
                            <i className="bi bi-person-fill"></i>
                            <span>Profile</span>
                        </NavLink>

                        <NavLink to="/pet" className="sidebar-link">
                            <i className="bi bi-feather"></i>
                            <span>Pet</span>
                        </NavLink>

                        <NavLink to="/leaderboard" className="sidebar-link">
                            <i className="bi bi-trophy-fill"></i>
                            <span>Leaderboard</span>
                        </NavLink>

                        <NavLink to="/achievements" className="sidebar-link">
                            <i className="bi bi-award-fill"></i>
                            <span>Achievements</span>
                        </NavLink>
                        
                        <NavLink to="/modules" className="sidebar-link">
                            <i className="bi bi-book-fill"></i>
                            <span>Modules</span>
                        </NavLink>
                        

                         <div className="streak-card">
                            <h3>Study Streak</h3>
                            <div className="streak-content">
                                <p className="streak-number">{player.streak}</p>
                                <p className="streak-days">Days</p>
                            </div>
                        </div>
                    
                            <button type="button" className="logout-button" onClick={handleLogout}>
                                <i className="bi bi-box-arrow-right"></i>
                                <span>Logout</span>
                            </button>
                    </nav>
                </div>
        
            </aside>
        </>
    );
}

export default NavMenu;