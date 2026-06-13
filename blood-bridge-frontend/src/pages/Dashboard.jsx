import { useAuth } from "../context/AuthContext";
import { Link } from "react-router-dom";
import { Droplets, Heart, Clock, CheckCircle } from "lucide-react";

export default function Dashboard() {
  const { user } = useAuth();

  const cards = [
    { title: "Request Blood", desc: "Create an urgent blood request", icon: <Droplets size={28} />, to: "/create-request", color: "#e53935" },
    { title: "Available to Donate", desc: "See requests matching your blood group nearby", icon: <Heart size={28} />, to: "/available-requests", color: "#43a047" },
    { title: "My Requests", desc: "Track your blood requests", icon: <Clock size={28} />, to: "/my-requests", color: "#1e88e5" },
    { title: "My Donations", desc: "View your donation history", icon: <CheckCircle size={28} />, to: "/my-donations", color: "#8e24aa" },
  ];

  return (
    <div className="container" style={{ padding: "40px 20px" }}>
      {/* Hero */}
      <div style={{
        background: "linear-gradient(135deg, #e53935, #c62828)",
        borderRadius: 20,
        padding: "40px 36px",
        marginBottom: 36,
        color: "white",
        position: "relative",
        overflow: "hidden"
      }}>
        <div style={{
          position: "absolute", right: -20, top: -20,
          width: 200, height: 200,
          background: "rgba(255,255,255,0.08)",
          borderRadius: "50%"
        }} />
        <div style={{
          position: "absolute", right: 60, bottom: -40,
          width: 150, height: 150,
          background: "rgba(255,255,255,0.05)",
          borderRadius: "50%"
        }} />
        <h1 style={{ fontSize: 28, fontWeight: 800, marginBottom: 8 }}>
          Welcome back, {user?.name}! 👋
        </h1>
        <p style={{ opacity: 0.85, fontSize: 15 }}>
          Every drop counts. You could save a life today.
        </p>
      </div>

      {/* Cards */}
      <div className="grid">
        {cards.map((card) => (
          <Link key={card.title} to={card.to} style={{ textDecoration: "none" }}>
            <div className="card" style={{
              cursor: "pointer",
              transition: "transform 0.2s, box-shadow 0.2s",
              borderTop: `4px solid ${card.color}`
            }}
              onMouseEnter={e => {
                e.currentTarget.style.transform = "translateY(-4px)";
                e.currentTarget.style.boxShadow = `0 8px 30px rgba(0,0,0,0.15)`;
              }}
              onMouseLeave={e => {
                e.currentTarget.style.transform = "translateY(0)";
                e.currentTarget.style.boxShadow = "var(--shadow)";
              }}
            >
              <div style={{
                width: 52, height: 52,
                background: card.color + "20",
                borderRadius: 14,
                display: "flex", alignItems: "center", justifyContent: "center",
                color: card.color,
                marginBottom: 16
              }}>
                {card.icon}
              </div>
              <h3 style={{ fontWeight: 700, fontSize: 16, marginBottom: 6 }}>{card.title}</h3>
              <p style={{ color: "var(--text2)", fontSize: 13 }}>{card.desc}</p>
            </div>
          </Link>
        ))}
      </div>
    </div>
  );
}