import { useState, useRef } from 'react';
import { Link, useNavigate  } from 'react-router-dom';
import logo from '@/assets/logo.png';
import { useAuth } from '@/hooks/useAuth'
import './Header.css';

export default function Header() {
  const { user, isAuthenticated, login } = useAuth();
  const [query, setQuery] = useState('');
  const inputRef = useRef();
  const navigate = useNavigate();

  const handleSearch = (e) => {
    e.preventDefault();
    const queryResult = query.trim()
    if (queryResult) {
      navigate('/search-results', { state: {searchQuery: queryResult} });
      inputRef.current?.blur();
    }
  }

  return (
    <header className="header">
      <nav className="container header-nav">
        <div className="header-nav-item header-nav-logo-container">
          <div>
            <Link to="/" className="header-link header-logo">
              <img src={logo} alt="Mediasphere" />
              <span className="header-logo-text">ediasphere</span>
            </Link>
          </div>
          <div>
            <form className="header-search-form" onSubmit={handleSearch}>
              <input ref={inputRef} type="text" value={query} onChange={(e) => setQuery(e.target.value)} placeholder="Поиск"/>
              <button type="submit">Найти</button>
            </form>
          </div>
        </div>
        <div className="header-nav-item">
          {isAuthenticated ? (
            <Link to={`/profile/${user.sub}`} className="header-link">
              <span className="header-link-text">Профиль</span>
            </Link>
          ) : (
            <button type="button" onClick={login} className="header-link header-link-button">
              <span className="header-link-text">Войти</span>
            </button>
          )
          }
        </div>
      </nav>
    </header>
  );
}