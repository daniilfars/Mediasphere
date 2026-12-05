import { Link} from 'react-router-dom';
import './UserCard.css';

export default function UserCard({ user }) {
    return (
    <div className="container user-container">
        <Link className="user-name" to={`/profile/${user.id}`}>{user.userName}</Link>
    </div>)
}