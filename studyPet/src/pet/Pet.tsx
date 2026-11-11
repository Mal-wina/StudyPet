{/* This page redirects to pet details if it exists, to pet create if not. */}
import { Navigate } from "react-router-dom";

function Pet(){
    const pet = null;

    if(pet){
        return(
        <Navigate to="/pet/details" replace />)
    } 
    else{
        return(
        <Navigate to="/pet/create" replace />)
    }

}

export default Pet;