import { BrowserRouter as Router, Routes, Route} from 'react-router-dom';
import NavMenu from './shared/NavMenu';
import HomePage from './home/HomePage';
import './App.css';

function App() {
 
  const handleLogout = () => {
    console.log("Logout");
  };


  return (
    <Router>
      <div className="app-layout">
        <NavMenu 
          nickname="Test User"
          profilePicture="profile-picture-1.webp"
          streak={1}
          onLogout={handleLogout}
          />

          <main className="page-content">
            <Routes>
              <Route path="/" element={<HomePage />} />
            </Routes>
          </main>
      </div>
    </Router>

  );
}

export default App;
