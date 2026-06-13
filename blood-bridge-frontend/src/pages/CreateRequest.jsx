import { useState } from "react";
import { useNavigate } from "react-router-dom";
import API from "../api/axios";
import toast from "react-hot-toast";
import { MapPin, Droplets } from "lucide-react";

const BLOOD_GROUPS = ["A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];

export default function CreateRequest() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [locating, setLocating] = useState(false);
  const [form, setForm] = useState({
    bloodGroupNeeded: "", latitude: "", longitude: "",
    hospitalName: "", city: "", unitsRequired: 1, description: ""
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
        toast.error("Could not get location");
        setLocating(false);
      }
    );
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.latitude) return toast.error("Please detect your location first");
    setLoading(true);
    try {
      const { data } = await API.post("/bloodrequest", {
        ...form,
        latitude: parseFloat(form.latitude),
        longitude: parseFloat(form.longitude),
        unitsRequired: parseInt(form.unitsRequired)
      });
      toast.success("Blood request created successfully!");
      navigate("/my-requests");
    } catch (err) {
      toast.error(err.response?.data?.error || "Failed to create request");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container" style={{ padding: "40px 20px", maxWidth: 600 }}>
      <h1 className="page-title">🩸 Request Blood</h1>

      <div className="card">
        <form onSubmit={handleSubmit}>
          <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: 12 }}>

            <div className="form-group">
              <label>Blood Group Needed</label>
              <select value={form.bloodGroupNeeded}
                onChange={e => setForm({ ...form, bloodGroupNeeded: e.target.value })} required>
                <option value="">Select blood group</option>
                {BLOOD_GROUPS.map(bg => <option key={bg} value={bg}>{bg}</option>)}
              </select>
            </div>

            <div className="form-group">
              <label>Units Required</label>
              <input type="number" min={1} max={10} value={form.unitsRequired}
                onChange={e => setForm({ ...form, unitsRequired: e.target.value })} required />
            </div>

            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>Hospital Name</label>
              <input placeholder="e.g. Apollo Hospital" value={form.hospitalName}
                onChange={e => setForm({ ...form, hospitalName: e.target.value })} />
            </div>

            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>City</label>
              <input placeholder="City" value={form.city}
                onChange={e => setForm({ ...form, city: e.target.value })} />
            </div>

            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>Description</label>
              <textarea rows={3} placeholder="Any additional details..."
                value={form.description}
                onChange={e => setForm({ ...form, description: e.target.value })}
                style={{ resize: "vertical" }} />
            </div>

            <div className="form-group" style={{ gridColumn: "1/-1" }}>
              <label>Location</label>
              <button type="button" className="btn btn-outline"
                style={{ width: "100%", display: "flex", alignItems: "center", justifyContent: "center", gap: 8 }}
                onClick={handleLocation} disabled={locating}>
                <MapPin size={16} />
                {locating ? "Detecting..." : form.latitude
                  ? `📍 ${parseFloat(form.latitude).toFixed(4)}, ${parseFloat(form.longitude).toFixed(4)}`
                  : "Detect My Location"}
              </button>
            </div>
          </div>

          <button type="submit" className="btn btn-primary"
            style={{ width: "100%", padding: 14, fontSize: 15 }}
            disabled={loading}>
            {loading ? "Submitting..." : "Submit Blood Request"}
          </button>
        </form>
      </div>
    </div>
  );
}