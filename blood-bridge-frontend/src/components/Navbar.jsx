import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useTheme } from "../context/ThemeContext";
import { Sun, Moon, Droplets, LogOut } from "lucide-react";

export default function Navbar() {
  const { user, logout } = useAuth();
  const { isDark, toggleTheme } = useTheme();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/login");
  };

  return (
    <nav style={{
      background: "var(--bg2)",
      borderBottom: "1px solid var(--border)",
      padding: "0 20px",
      position: "sticky",
      top: 0,
      zIndex: 100,
      boxShadow: "var(--shadow)"
    }}>
      <div className="container" style={{
        display: "flex",
        alignItems: "center",
        justifyContent: "space-between",
        height: 64
      }}>
        {/* Logo */}
        <Link to="/dashboard" style={{
          display: "flex",
          alignItems: "center",
          gap: 8,
          textDecoration: "none",
          color: "var(--primary)",
          fontWeight: 800,
          fontSize: 20
        }}>
          <Droplets size={28} />
          BloodBridge
        </Link>

        {/* Nav Links */}
        {user && (
          <div style={{ display: "flex", gap: 8, alignItems: "center" }}>
            <NavLink to="/dashboard">Dashboard</NavLink>
            <NavLink to="/create-request">Request Blood</NavLink>
            <NavLink to="/available-requests">Donate</NavLink>
            <NavLink to="/my-requests">My Requests</NavLink>
            <NavLink to="/my-donations">My Donations</NavLink>
          </div>
        )}

        {/* Right side */}
<div style={{ display: "flex", alignItems: "center", gap: 12 }}>
  <button
    onClick={toggleTheme}
    className="btn btn-outline btn-sm"
    style={{ display: "flex", alignItems: "center", gap: 4 }}
  >
    {isDark ? <Sun size={16} /> : <Moon size={16} />}
  </button>

  {user ? (
    <>
      <span style={{ fontSize: 14, color: "var(--text2)" }}>
        👋 {user.name}
      </span>
      <button
        onClick={handleLogout}
        className="btn btn-outline btn-sm"
        style={{ display: "flex", alignItems: "center", gap: 4, color: "var(--primary)", borderColor: "var(--primary)" }}
      >
        <LogOut size={14} /> Logout
      </button>
    </>
  ) : null}
</div>
      </div>
    </nav>
  );
}

function NavLink({ to, children }) {
  return (
    <Link to={to} style={{
      textDecoration: "none",
      color: "var(--text2)",
      fontSize: 14,
      fontWeight: 500,
      padding: "6px 12px",
      borderRadius: 8,
      transition: "all 0.2s"
    }}
      onMouseEnter={e => {
        e.target.style.color = "var(--primary)";
        e.target.style.background = "var(--bg3)";
      }}
      onMouseLeave={e => {
        e.target.style.color = "var(--text2)";
        e.target.style.background = "transparent";
      }}
    >
      {children}
    </Link>
  );
}