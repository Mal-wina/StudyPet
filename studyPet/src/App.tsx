import { BrowserRouter as Router, Routes, Route} from 'react-router-dom'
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
import ModuleTaskCreate from './moduletask/ModuleTaskCreate';
import Login from './auth/Login';
import Register from './auth/Register';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import ProtectedRoute from './auth/ProtectedRoute';
import ModuleCreate from './module/ModuleCreate';
import ModuleEdit from './module/ModuleEdit';
import AdminRoute from './auth/AdminRoute';
import ModuleTaskEdit from './moduletask/ModuleTaskEdit';


const queryClient = new QueryClient();


function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <Router>
        <div className="app-layout">
          <NavMenu
            nickname="Test User"
            profilePicture="profile-picture-1.webp"
            streak={1}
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
                  <Route path="modules/:moduleId/tasks/create" element={<ModuleTaskCreate />} />
                  <Route element={<AdminRoute />}>
                  <Route path="moduletasks/:id/edit" element={<ModuleTaskEdit />} />
                  <Route path="modules/create" element={<ModuleCreate />} />
                  <Route path="modules/:id/edit" element={<ModuleEdit />} />
                  </Route>
                  <Route path="/leaderboard" element={<LeaderboardPage />} />
                </Route>
              </Routes>
            </main>
        </div>
      </Router>
    </QueryClientProvider>
  );
}

export default App;