import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { Toaster } from "react-hot-toast";
import { AuthProvider } from "./context/AuthContext";
import { ThemeProvider } from "./context/ThemeContext";
import ProtectedRoute from "./components/ProtectedRoute";
import Navbar from "./components/Navbar";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Dashboard from "./pages/Dashboard";
import CreateRequest from "./pages/CreateRequest";
import AvailableRequests from "./pages/AvailableRequests";
import MyRequests from "./pages/MyRequests";
import MyDonations from "./pages/MyDonations";
import RequestDetails from "./pages/RequestDetails";

export default function App() {
  return (
    <ThemeProvider>
      <AuthProvider>
        <BrowserRouter>
          <Navbar />
          <Toaster position="top-right" />
          <Routes>
            <Route path="/" element={<Navigate to="/login" replace />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/dashboard" element={
              <ProtectedRoute><Dashboard /></ProtectedRoute>
            } />
            <Route path="/create-request" element={
              <ProtectedRoute><CreateRequest /></ProtectedRoute>
            } />
            <Route path="/available-requests" element={
              <ProtectedRoute><AvailableRequests /></ProtectedRoute>
            } />
            <Route path="/my-requests" element={
              <ProtectedRoute><MyRequests /></ProtectedRoute>
            } />
            <Route path="/my-donations" element={
              <ProtectedRoute><MyDonations /></ProtectedRoute>
            } />
            <Route path="/request/:requestId" element={
              <ProtectedRoute><RequestDetails /></ProtectedRoute>
            } />
            {/* Catch all unknown routes */}
            <Route path="*" element={<Navigate to="/login" replace />} />
          </Routes>
        </BrowserRouter>
      </AuthProvider>
    </ThemeProvider>
  );
}