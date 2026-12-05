
module.exports = {
  testEnvironment: 'jsdom',

  transform: {
    '^.+\\.[jt]sx?$': 'babel-jest'
  },

  setupFiles: ['<rootDir>/src/polyfills.js'],

  setupFilesAfterEnv: ['<rootDir>/src/setupTests.js'],

  moduleNameMapper: {
    '\\.(css|less|scss)$': '<rootDir>/src/styleMock.js'
  }
};
