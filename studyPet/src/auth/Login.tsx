import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from './AuthContext'
import './Account.css'

// Adapted from the course demo "Demo-react-10-authentication-frontend" by Baifan Zhou (ITPE3200, OsloMet)

function LoginPage(){
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
    const { login } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = async (e: React.SyntheticEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError(null);
        setIsSubmitting(true);
        try {
            await login({ email, password });
            navigate('/');
        } catch (err) {
            if (err instanceof Error) {
                setError(err.message);
            } else {
                setError('Invalid email or password.');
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
                <input
                    id="email"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    disabled={isSubmitting}
                    required
                />
            </div>

            <div className="account-form-group">
                <label htmlFor="password">Password</label>
                <input
                    id="password"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    disabled={isSubmitting}
                    required
                />
            </div>

            <div className="account-buttons">
                <button type="submit" className="all-buttons" disabled={isSubmitting}>
                    {isSubmitting ? 'Logging in...' : 'Log in'}
                </button>
                <Link to="/register" className="all-buttons">
                    Create an account
                </Link>
            </div>
        </form>
    </div>
</section>
    )
};

export default LoginPage;