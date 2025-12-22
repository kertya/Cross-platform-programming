const request = require('supertest');
const API_URL = 'http://localhost:5153'; // Перевірте свій порт у launchSettings.json

describe('EduTrack Integration Tests', () => {
  const versions = ['v1', 'v2'];

  versions.forEach(v => {
    test(`${v.toUpperCase()} - GET /students should return 200`, async () => {
      const res = await request(API_URL).get(`/api/${v}/students`);
      expect(res.statusCode).toEqual(200);
      
      if (v === 'v2') {
        expect(res.body).toHaveProperty('totalCount');
      }
    });
  });
});