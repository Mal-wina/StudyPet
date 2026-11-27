// stops students from opening admin pages by typing the address.

import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from './AuthContext';

function AdminRoute(){
    const { user } = useAuth();

    if (user?.role !== 'Admin') return <Navigate to="/modules" replace />;
    return <Outlet />;
}

export default AdminRoute;