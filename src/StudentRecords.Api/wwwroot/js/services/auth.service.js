(function () {
  'use strict';

  angular.module('srmsApp').factory('AuthService', [
    '$http', '$q', '$window',
    function ($http, $q, $window) {
      var KEY = 'srms.accessToken';
      var state = { user: null, token: null, loading: false };

      function clear() {
        state.user = null;
        state.token = null;
        $window.sessionStorage.removeItem(KEY);
      }

      // JWT payloads are base64url encoded. Decode defensively: a token is
      // untrusted input and malformed values must never escape as exceptions.
      function decodePayload(token) {
        if (typeof token !== 'string') return null;
        var parts = token.split('.');
        if (parts.length !== 3 || !parts[1]) return null;
        try {
          var base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/');
          while (base64.length % 4) base64 += '=';
          var json = $window.atob(base64);
          // atob returns a binary string; decode UTF-8 JSON safely.
          var bytes = [];
          for (var i = 0; i < json.length; i++) bytes.push('%' + ('00' + json.charCodeAt(i).toString(16)).slice(-2));
          return JSON.parse(decodeURIComponent(bytes.join('')));
        } catch (e) {
          return null;
        }
      }

      function expired(token) {
        var payload = decodePayload(token);
        if (!payload || typeof payload.exp !== 'number' || !isFinite(payload.exp)) return true;
        return payload.exp <= Math.floor(Date.now() / 1000);
      }

      function restore() {
        var token = $window.sessionStorage.getItem(KEY);
        if (!token || expired(token)) {
          clear();
          return $q.resolve(null);
        }
        state.token = token;
        return $http.get('/api/auth/me').then(function (response) {
          state.user = response.data;
          return state.user;
        }, function () {
          clear();
          return null;
        });
      }

      return {
        state: state,
        restore: restore,
        ensure: function () {
          return state.user ? $q.resolve(state.user) : restore().then(function (user) {
            if (!user) return $q.reject('unauthorized');
            return user;
          });
        },
        login: function (payload) {
          return $http.post('/api/auth/login', payload).then(function (response) {
            state.token = response.data.accessToken;
            if (!state.token || expired(state.token)) {
              clear();
              return $q.reject({ status: 0, data: { detail: 'The server returned an invalid access token.' } });
            }
            $window.sessionStorage.setItem(KEY, state.token);
            state.user = response.data.user;
            return state.user;
          });
        },
        register: function (payload) { return $http.post('/api/auth/register', payload); },
        logout: clear,
        token: function () {
          var token = state.token || $window.sessionStorage.getItem(KEY);
          if (token && expired(token)) {
            clear();
            return null;
          }
          state.token = token || null;
          return token || null;
        }
      };
    }
  ]);
})();
