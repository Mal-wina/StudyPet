import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import HomePage from './home/HomePage'
import './App.css'
import NavMenu from './shared/NavMenu'


const queryClient = new QueryClient()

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
