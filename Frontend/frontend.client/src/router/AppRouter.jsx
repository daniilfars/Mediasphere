import { Routes, Route } from 'react-router-dom';
import Profile from '../pages/Profile';
import Feed from '../pages/Feed';
import EditPost from '../pages/EditPost';
import CreatePost from '../pages/CreatePost';
import Followers from '../pages/Followers';
import Followings from '../pages/Followings';
import PostComments from '../pages/PostComments';
import SearchPage from '../pages/SearchPage';
import PeoplePage from '../pages/PeoplePage';
import SearchPosts from '../pages/SearchPosts';

export default function AppRouter() {
  return (
    <Routes>
      <Route path="/" element={<Feed />} />
      <Route path="/profile/:id" element={<Profile />} />
      <Route path="/post/:id/edit" element={<EditPost />} />
      <Route path="/post/:id/comments" element={<PostComments />} />
      <Route path="/post/create" element={<CreatePost />} />
      <Route path="/followers/:userName/:id" element={<Followers />} />
      <Route path="/followings/:userName/:id" element={<Followings />} />
      <Route path="/search-results" element={<SearchPage/>} />
      <Route path="/people" element={<PeoplePage/>} />
      <Route path="/search-posts-result" element={<SearchPosts/>} />
    </Routes>
  );
}