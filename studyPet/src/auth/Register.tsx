import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import type { RegisterDto } from '../types/auth'
import * as authService from './AuthService'
import './Account.css'

// Adapted from the course demo "Demo-react-10-authentication-frontend" by Baifan Zhou (ITPE3200, OsloMet)

function RegisterPage(){
    const [formData, setFormData] = useState<RegisterDto>({
        username: '',
        email: '',
        password: '',
        profilePicture: 'profile-picture-1.webp',
    });
    const [confirmPassword, setConfirmPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
    const navigate = useNavigate();

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e: React.SyntheticEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError(null);

        if (formData.password !== confirmPassword) {
            setError('The passwords do not match.');
            return;
        }

        setIsSubmitting(true);
        try {
            await authService.register(formData);
            navigate('/login');
        } catch (err) {
            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError('An unknown error occurred.');
            }
        } finally {
            setIsSubmitting(false);
        }
    };

    return(
<section className="account-page">
    <div className="account-card">
        <h1>StudyPet</h1>

        <form onSubmit={handleSubmit}>
            {error && <div className="validation-message">{error}</div>}

            <div className="account-form-group">
                <label htmlFor="email">Email</label>
                <input id="email" name="email" type="email" value={formData.email}
                    onChange={handleChange} disabled={isSubmitting} required />
            </div>

            <div className="account-form-group">
                <label htmlFor="username">Nickname</label>
                <input id="username" name="username" type="text" value={formData.username}
                    onChange={handleChange} disabled={isSubmitting}
                    required minLength={3} maxLength={30} />
            </div>

            <div className="account-form-group">
                <label htmlFor="password">Password</label>
                <input id="password" name="password" type="password" value={formData.password}
                    onChange={handleChange} disabled={isSubmitting}
                    required minLength={6} maxLength={100} />
            </div>

            <div className="account-form-group">
                <label htmlFor="confirmPassword">Confirm Password</label>
                <input id="confirmPassword" type="password" value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)} disabled={isSubmitting} required />
            </div>

            <div className="account-form-group">
                <label>Choose profile picture</label>

                <div className="profile-picture-choice">
                    <label>
                        <input type="radio" name="profilePicture" value="profile-picture-1.webp"
                            checked={formData.profilePicture === 'profile-picture-1.webp'}
                            onChange={handleChange} />
                        <img src="/images/profile-picture-1.webp" alt="Profile picture 1" />
                    </label>

                    <label>
                        <input type="radio" name="profilePicture" value="profile-picture-2.webp"
                            checked={formData.profilePicture === 'profile-picture-2.webp'}
                            onChange={handleChange} />
                        <img src="/images/profile-picture-2.webp" alt="Profile picture 2" />
                    </label>
                </div>
            </div>

            <button type="submit" className="all-buttons" disabled={isSubmitting}>
                {isSubmitting ? 'Creating account...' : 'Create Account'}
            </button>
        </form>

        <div className="back-to-login">
            <p>I already have an account!</p>
            <Link to="/login">Log in</Link>
        </div>
    </div>
</section>
    )
};

export default RegisterPage;