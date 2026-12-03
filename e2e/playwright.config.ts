import { defineConfig } from '@playwright/test';

const apiUrl = 'http://127.0.0.1:5217';
const clientUrl = 'http://127.0.0.1:4217';

export default defineConfig({
  testDir: './tests',
  timeout: 30_000,
  workers: 1,
  fullyParallel: false,
  reporter: [
    ['list'],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
    ['junit', { outputFile: 'test-results/e2e.junit.xml' }],
  ],
  use: {
    baseURL: clientUrl,
    trace: 'retain-on-failure',
  },
  webServer: [
    {
      command:
        'dotnet run --project server/FitnessCenter.Api -c Release --no-launch-profile --urls http://127.0.0.1:5217',
      cwd: '..',
      url: `${apiUrl}/health`,
      reuseExistingServer: false,
      timeout: 180_000,
      env: {
        Mongo__ConnectionString: process.env.Mongo__ConnectionString ?? 'mongodb://127.0.0.1:27017',
        Mongo__Database: process.env.Mongo__Database ?? 'fitness-e2e',
        ASPNETCORE_ENVIRONMENT: 'Development',
      },

    },
    {
      command: 'npx ng serve --port 4217 --host 127.0.0.1 --proxy-config ../e2e/proxy.conf.json',
      cwd: '../client',
      url: clientUrl,
      reuseExistingServer: false,
      timeout: 180_000,
      env: {
        NG_CLI_ANALYTICS: 'false',
      },
    },
  ],
});
