# NurQalam Backend API Documentation

**Tech Stack:** .NET 10 · PostgreSQL · JWT Authentication · EF Core  
**Base URL:** `/api/v1`  
**Auth Header:** `Authorization: Bearer <token>`

---

## Authentication

### 1. Register

**`POST /api/v1/auth/register`** — No auth required

**Request Body**
```json
{
  "email": "ahmad@example.com",
  "username": "Ahmad",
  "password": "securePass123"
}
```

**Response `200 OK`**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userId": 1,
  "username": "Ahmad",
  "email": "ahmad@example.com"
}
```

**Errors:** `400` email or username already taken

---

### 2. Login

**`POST /api/v1/auth/login`** — No auth required

**Request Body**
```json
{
  "email": "ahmad@example.com",
  "password": "securePass123"
}
```

**Response `200 OK`** — Same shape as register

**Errors:** `401` invalid credentials

---

## Progress

### 3. Get Progress Summary

**`GET /api/v1/progress/summary`** — 🔒 Auth required

Fetches combined streak + XP + lesson stats. Called by Dashboard on load.

**Response `200 OK`**
```json
{
  "currentStreakDays": 7,
  "totalXp": 60,
  "completedLessonsCount": 2,
  "isActivityRecordedToday": true
}
```

---

## Learning

### 4. Get Lessons List

**`GET /api/v1/learning/lessons`** — 🔒 Auth required

Returns all 5 lesson definitions with the user's per-lesson completion status. Used by the Tajweed Lesson screen.

**Response `200 OK`**
```json
[
  {
    "id": 1,
    "title": "Ba — ب",
    "arabicText": "بَاءٌ",
    "description": "Master the letter Ba: its articulation point, essential Ghunnah, and Qalqalah rules in context.",
    "rewardXp": 20,
    "isPremium": false,
    "isCompleted": true
  },
  {
    "id": 3,
    "title": "Qaf — ق",
    "arabicText": "قَافٌ",
    "description": "Deep throat Qaf: its Qalqalah, elongation rules, and distinction from Kaf.",
    "rewardXp": 30,
    "isPremium": true,
    "isCompleted": false
  }
]
```

**Seeded Lessons**

| id | Title | isPremium | rewardXp |
|----|-------|-----------|---------|
| 1 | Ba — ب | false | 20 |
| 2 | Meem — م | false | 20 |
| 3 | Qaf — ق | true | 30 |
| 4 | Ain — ع | true | 30 |
| 5 | Kha — خ | true | 30 |

---

### 5. Complete a Lesson

**`POST /api/v1/learning/complete-lesson`** — 🔒 Auth required

Marks a lesson complete. Awards XP and updates the daily streak atomically.  
**Idempotent** — calling again for the same lesson returns current stats with `xpEarned: 0`.

**Request Body**
```json
{
  "contentId": 1
}
```

**Response `200 OK`**
```json
{
  "xpEarned": 20,
  "totalXp": 60,
  "completedLessonsCount": 2,
  "currentStreakDays": 3
}
```

**Errors:** `404` contentId not found

---

## Quran

### 6. Get Surah List

**`GET /api/v1/quran/surahs`** — 🔒 Auth required

Returns all seeded surahs (metadata only, no ayah text). Used by the Reading screen surah picker.

**Response `200 OK`**
```json
[
  {
    "id": 1,
    "number": 1,
    "arabicName": "الفاتحة",
    "nameTransliterated": "Al-Fatiha",
    "nameTranslation": "The Opening",
    "totalAyahs": 7,
    "revelationType": "Meccan",
    "juzNumber": 1
  },
  {
    "id": 2,
    "number": 2,
    "arabicName": "البقرة",
    "nameTransliterated": "Al-Baqarah",
    "nameTranslation": "The Cow",
    "totalAyahs": 286,
    "revelationType": "Medinan",
    "juzNumber": 1
  }
]
```

**Seeded Surahs:** 1–12, 36, 67, 112–114 (17 surahs)

---

### 7. Get Surah Ayahs

**`GET /api/v1/quran/surahs/{id}/ayahs`** — 🔒 Auth required

Returns a surah with all stored ayahs including tajweed-annotated HTML for the Reading screen.

**Path Param:** `id` — surah database ID

**Response `200 OK`**
```json
{
  "surahId": 2,
  "number": 2,
  "arabicName": "البقرة",
  "nameTransliterated": "Al-Baqarah",
  "nameTranslation": "The Cow",
  "totalAyahs": 286,
  "revelationType": "Medinan",
  "juzNumber": 1,
  "ayahs": [
    {
      "number": 1,
      "arabicText": "الۤمۤ",
      "arabicHtml": "<span class=\"tj-madd\">الۤمۤ</span>",
      "translation": ""
    },
    {
      "number": 2,
      "arabicText": "ذَٰلِكَ ٱلۡكِتَٰبُ لَا رَيۡبَۛ فِيهِۛ هُدًى لِّلۡمُتَّقِينَ",
      "arabicHtml": "ذَٰلِكَ ٱلۡكِتَٰبُ لَا <span class=\"tj-ghunna\">رَيۡبَۛ</span> فِيهِۛ هُدًى لِّلۡ<span class=\"tj-ikhfa\">مُتَّقِينَ</span>",
      "translation": "This is the Book about which there is no doubt, a guidance for those conscious of Allah."
    }
  ]
}
```

**Tajweed CSS Classes**

| Class | Rule | Color |
|-------|------|-------|
| `tj-ghunna` | Ghunnah | Red |
| `tj-madd` | Madd | Blue |
| `tj-qalqalah` | Qalqalah | Purple |
| `tj-ikhfa` | Ikhfa | Green |
| `tj-idgham` | Idgham | Orange |

**Seeded Ayahs:** Al-Fatiha (1–7), Al-Baqarah (1–7)

**Errors:** `404` surah not found

---

## Profile

### 8. Get Profile

**`GET /api/v1/profile`** — 🔒 Auth required

Returns full user profile with computed user level and all 12 badge definitions with live earned/locked status. Used by the Profile screen.

**Response `200 OK`**
```json
{
  "username": "Ahmad",
  "email": "ahmad@example.com",
  "userLevel": "Beginner Reciter",
  "totalXp": 60,
  "currentStreak": 3,
  "completedLessonsCount": 2,
  "badges": [
    { "id": 1,  "icon": "🌙", "label": "First Week",     "condition": "Complete 7 daily sessions",  "earned": false },
    { "id": 2,  "icon": "⭐", "label": "Qaida Complete", "condition": "Finish all Qaida lessons",   "earned": false },
    { "id": 3,  "icon": "🔥", "label": "14-Day Streak",  "condition": "14 consecutive days",        "earned": false },
    { "id": 4,  "icon": "📖", "label": "100 Ayahs",       "condition": "Read 100 ayahs",             "earned": true  },
    { "id": 5,  "icon": "🕌", "label": "Al-Fatiha",       "condition": "Complete Surah Al-Fatiha",   "earned": true  },
    { "id": 6,  "icon": "💎", "label": "30-Day Streak",   "condition": "30 consecutive days",        "earned": false },
    { "id": 7,  "icon": "🎓", "label": "Tajweed Master",  "condition": "Complete all Tajweed lessons","earned": false },
    { "id": 8,  "icon": "🌟", "label": "500 Ayahs",       "condition": "Read 500 ayahs",             "earned": false },
    { "id": 9,  "icon": "📿", "label": "Daily Dhikr",     "condition": "7 days of remembrance",      "earned": false },
    { "id": 10, "icon": "🏅", "label": "Top Reciter",     "condition": "Reach 1000 XP",              "earned": false },
    { "id": 11, "icon": "🤲", "label": "Juz Complete",    "condition": "Read full Juz 1",            "earned": false },
    { "id": 12, "icon": "☀️", "label": "Morning Reader",  "condition": "10 morning sessions",        "earned": false }
  ]
}
```

**User Level Thresholds**

| Level | XP Needed |
|-------|----------|
| New Learner | 0 |
| Beginner Reciter | 50 |
| Intermediate Reciter | 200 |
| Advanced Reciter | 500 |

**Badge Conditions (server-computed)**

| id | Badge | Condition |
|----|-------|-----------|
| 1 | First Week | completedLessons ≥ 7 |
| 2 | Qaida Complete | completedLessons ≥ 5 |
| 3 | 14-Day Streak | streak ≥ 14 |
| 4 | 100 Ayahs | totalXp ≥ 100 |
| 5 | Al-Fatiha | completedLessons ≥ 1 |
| 6 | 30-Day Streak | streak ≥ 30 |
| 7 | Tajweed Master | completedLessons ≥ 5 |
| 8 | 500 Ayahs | totalXp ≥ 500 |
| 9 | Daily Dhikr | streak ≥ 7 |
| 10 | Top Reciter | totalXp ≥ 1000 |
| 11 | Juz Complete | completedLessons ≥ 3 |
| 12 | Morning Reader | completedLessons ≥ 10 |

**Errors:** `404` user not found

---

## Database Schema

```
auth schema
  users                  id · email · username · password_hash · created_at

learning schema
  user_progress          id · user_id · current_streak_days · last_activity_date
  progress_track         id · user_id · total_xp · completed_lessons_count
  learning_content       id · title · arabic_text · description · reward_xp · is_premium
  lesson_completion      id · user_id · content_id · completed_at
                         UNIQUE (user_id, content_id)

quran schema
  surah                  id · number · arabic_name · name_transliterated · name_translation
                            · total_ayahs · revelation_type · juz_number
  ayah                   id · surah_id · number · arabic_text · arabic_html · translation
                         UNIQUE (surah_id, number)
```

---

## Local Setup

```bash
# appsettings.Development.json
{
  "ConnectionStrings": {
    "Postgres": "Host=localhost;Port=5432;Database=quranapp;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Key": "your-minimum-32-character-secret-key",
    "Issuer": "quranapp",
    "Audience": "quranapp"
  }
}

# Apply all migrations + seed data
dotnet ef database update

# Run API (port 5169 by default)
dotnet run
```

API explorer: `http://localhost:5169/scalar`

Angular dev proxy (`proxy.conf.json`) forwards `/api/*` → `http://localhost:5169` — no CORS setup needed.
