const express = require('express');
const mysql = require('mysql2/promise');


const app = express();
app.use(express.json());

const pool = mysql.createPool({
  host: 'localhost',
  user: 'root',
  password: '******',  // Saját MySQL root jelszó
  database: 'ingatlan'         // ← Itt a változtatás!
});

// Teszt kapcsolat induláskor
(async () => {
  try {
    const conn = await pool.getConnection();
    console.log('✅ MySQL kapcsolat OK: ingatlan adatbázis!');
    conn.release();
  } catch (err) {
    console.error('❌ MySQL hiba:', err.message);
  }
})();

// 6. GET /api/ingatlan
app.get('/api/ingatlan', async (req, res) => {
  try {
    const [rows] = await pool.query(`
      SELECT re.id, re.categoryId, c.name AS kategoriaNev,
             re.description AS leiras, re.createAt AS hirdetesDatuma,
             re.freeofcharge AS tehermentes, re.ar, re.imageUrl AS kepUrl
      FROM realestates re 
      JOIN categories c ON re.categoryId = c.id
    `);
    res.json(rows.map(r => ({...r, tehermentes: !!r.tehermentes})));
  } catch (err) {
    console.error('Lekérdezés hiba:', err.message);
    res.status(500).json({hiba: err.message});
  }
});

// 7. POST /api/ingatlan
app.post('/api/ingatlan', async (req, res) => {
  try {
    const {kategoriaId, leiras, hirdetesDatuma, tehermentes, ar, kepUrl} = req.body;
    
    if (!kategoriaId || !leiras || tehermentes == null || !ar || !kepUrl) {
      return res.status(400).json({uzenet: 'Hiányos adatok'});
    }

    const [result] = await pool.execute(`
      INSERT INTO realestates 
        (categoryId, description, createAt, freeofcharge, ar, imageUrl)
      VALUES (?, ?, COALESCE(?, CURRENT_DATE()), ?, ?, ?)
    `, [kategoriaId, leiras, hirdetesDatuma, tehermentes ? 1 : 0, ar, kepUrl]);

    const [rows] = await pool.execute(`
      SELECT re.id, re.categoryId, c.name AS kategoriaNev,
             re.description AS leiras, re.createAt AS hirdetesDatuma,
             re.freeofcharge AS tehermentes, re.ar, re.imageUrl AS kepUrl
      FROM realestates re JOIN categories c ON re.categoryId = c.id
      WHERE re.id = ?
    `, [result.insertId]);
    
    res.status(201).json(rows[0]);
  } catch (err) {
    console.error('Beszúrás hiba:', err.message);
    res.status(500).json({hiba: err.message});
  }
});

// 8. DELETE /api/ingatlan/:id
app.delete('/api/ingatlan/:id', async (req, res) => {
  try {
    const [result] = await pool.execute(
      'DELETE FROM realestates WHERE id = ?', [req.params.id]
    );
    
    if (result.affectedRows === 0) {
      return res.status(404).json({uzenet: 'Az ingatlan nem létezik'});
    }
    res.status(204).send();
  } catch (err) {
    console.error('Törlés hiba:', err.message);
    res.status(500).json({hiba: err.message});
  }
});

app.listen(5000, () => {
  console.log('🚀 Backend fut: http://localhost:5000');
  console.log('📋 Teszt: http://localhost:5000/api/ingatlan');
});
