import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useTheme } from "../context/ThemeContext";
import API from "../api/axios";
import toast from "react-hot-toast";
import { Droplets, Sun, Moon, MapPin } from "lucide-react";

const BLOOD_GROUPS = ["A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];

export default function Register() {
  const { isDark, toggleTheme } = useTheme();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [locating, setLocating] = useState(false);
  const [form, setForm] = useState({
    fullName: "", phoneNumber: "", email: "",
    password: "", bloodGroup: "", city: "",
    latitude: "", longitude: ""
  });

  const handleLocation = () => {
    setLocating(true);
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        setForm(f => ({
          ...f,
          latitude: pos.coords.latitude.toString(),
          longitude: pos.coords.longitude.toString()
        }));
        toast.success("Location detected!");
        setLocating(false);
      },
      () => {
        toast.error("Could not get location. Please enter manually.");
        setLocating(false);
      }
    );
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    try {
      await API.post("/auth/register", {
        ...form,
        latitude: parseFloat(form.latitude),
        longitude: parseFloat(form.longitude)
      });
      toast.success("Registered successfully! Please login.");
      navigate("/login");
    } catch (err) {
      toast.error(err.response?.data?.message || "Registration failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{
      minHeight: "100vh",
      background: "var(--bg)",
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      padding: 20
    }}>
      <button
        onClick={toggleTheme}
        className="btn btn-outline btn-sm"
        style={{ position: "fixed", top: 20, right: 20 }}
      >
        {isDark ? <Sun size={16} /> : <Moon size={16} />}
      </button>

      <div className="card" style={{ width: "100%", maxWidth: 480 }}>
        <div style={{ textAlign: "center", marginBottom: 28 }}>
          <div style={{
            width: 64, height: 64,
            background: "var(--primary)",
            borderRadius: 16,
            display: "flex", alignItems: "center", justifyContent: "center",
            margin: "0 auto 16px"
          }}>
            <Droplets size={32} color="white" />
          </div>
          <h1 style={{ fontSize: 24, fontWeight: 800 }}>Create Account</h1>
          <p style={{ color: "var(--text2)", fontSize: 14, marginTop: 6 }}>
            Join BloodBridge and save lives
          </p>
        </div>

        <form onSubmit={handleSubmit}>
          <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 12 }}>
            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>Full Name</label>
              <input placeholder="Your full name" value={form.fullName}
                onChange={e => setForm({ ...form, fullName: e.target.value })} required />
            </div>

            <div className="form-group">
              <label>Phone Number</label>
              <input placeholder="10-digit number" value={form.phoneNumber}
                onChange={e => setForm({ ...form, phoneNumber: e.target.value })} required />
            </div>

            <div className="form-group">
              <label>Email (optional)</label>
              <input type="email" placeholder="email@example.com" value={form.email}
                onChange={e => setForm({ ...form, email: e.target.value })} />
            </div>

            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>Password</label>
              <input type="password" placeholder="Create a strong password" value={form.password}
                onChange={e => setForm({ ...form, password: e.target.value })} required />
            </div>

            <div className="form-group">
              <label>Blood Group</label>
              <select value={form.bloodGroup}
                onChange={e => setForm({ ...form, bloodGroup: e.target.value })}>
                <option value="">Select blood group</option>
                {BLOOD_GROUPS.map(bg => (
                  <option key={bg} value={bg}>{bg}</option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label>City</label>
              <input placeholder="Your city" value={form.city}
                onChange={e => setForm({ ...form, city: e.target.value })} required />
            </div>
          </div>

          {/* Location */}
          <div style={{ marginBottom: 16 }}>
            <label>Location</label>
            <button
              type="button"
              className="btn btn-outline"
              style={{ width: "100%", display: "flex", alignItems: "center", justifyContent: "center", gap: 8 }}
              onClick={handleLocation}
              disabled={locating}
            >
              <MapPin size={16} />
              {locating ? "Detecting..." : form.latitude ? `📍 ${parseFloat(form.latitude).toFixed(4)}, ${parseFloat(form.longitude).toFixed(4)}` : "Detect My Location"}
            </button>
          </div>

          <button type="submit" className="btn btn-primary"
            style={{ width: "100%", padding: 14, fontSize: 15 }}
            disabled={loading}>
            {loading ? "Creating account..." : "Create Account"}
          </button>
        </form>

        <p style={{ textAlign: "center", marginTop: 20, fontSize: 14, color: "var(--text2)" }}>
          Already have an account?{" "}
          <Link to="/login" style={{ color: "var(--primary)", fontWeight: 600 }}>Login</Link>
        </p>
      </div>
    </div>
  );
}