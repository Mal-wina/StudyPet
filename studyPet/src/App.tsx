import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import HomePage from './home/HomePage'
import './App.css'
import NavMenu from './shared/NavMenu'
import LeaderboardPage from './leaderboard/LeaderboardPage';
import Pet from './pet/Pet';
import PetCreate from './pet/PetCreate';
import PetDetails from './pet/PetDetails';
import PetEdit from './pet/PetEdit';
import PetDelete from './pet/PetDelete';
import ProfileIndex from './profile/ProfileIndex';
import AchievementsIndex from './achievements/AchievementsIndex';
import ModuleDetails from './module/ModuleDetails';
import ModulePage from './module/ModulePage';
import Login from './auth/Login';
import Register from './auth/Register';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import ProtectedRoute from './auth/ProtectedRoute';


const queryClient = new QueryClient();


function App() {
 
  const handleLogout = () => {
    console.log("Logout");
  };


  return (
    <QueryClientProvider client={queryClient}>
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
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />

                <Route element={<ProtectedRoute />}>
                <Route path="/" element={<HomePage />} />
                <Route path="/profile" element={<ProfileIndex />} />
                <Route path="pet" element={<Pet />} />
                <Route path="pet/create" element={<PetCreate />} />
                <Route path="pet/details" element={<PetDetails />} />
                <Route path="pet/edit" element={<PetEdit />} />
                <Route path="pet/delete" element={<PetDelete />} />
                <Route path="achievements" element={<AchievementsIndex />} />
                <Route path="modules" element={<ModulePage />} />
                <Route path="modules/:id" element={<ModuleDetails />} />
                <Route path="/leaderboard"
                element={
                  <LeaderboardPage
                    pets={[
                      {
                        name: "Luna",
                        petType: "owl",
                        weightGrams: 4300,
                        nickname: "Malwina"
                      },
                      {
                        name: "Neo",
                        petType: "wolf",
                        weightGrams: 5000,
                        nickname: "Test"
                      }
                    ]}
                    currentPage={1}
                    totalPages={1}
                    hasNextPage={false}
                  />
                }
                />
                </Route>
              </Routes>
            </main>
        </div>
      </Router>
    </QueryClientProvider>
  );
}

export default App;
