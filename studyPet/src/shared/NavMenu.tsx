import { NavLink, useNavigate } from "react-router-dom";
import { useState } from "react";
import { useAuth } from "../auth/AuthContext"
import "./NavMenu.css";


interface NavMenuProps {
    nickname: string;
    profilePicture: string;
    streak: number;
}

function NavMenu({
    nickname, 
    profilePicture,
    streak
}: NavMenuProps) {
    
    const { logout } = useAuth();
    const navigate = useNavigate();
    const [menuOpen, setMenuOpen] = useState(false);

    

    const handleLogout = () => {
        logout(),
        navigate('/login');
    }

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
                    <img className="profile-picture" src={`/images/${profilePicture}`} alt="Profile picture"/>
                 
                    <div className="profile-info">
                    <h2>{nickname}</h2>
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
                                <p className="streak-number">{streak}</p>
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