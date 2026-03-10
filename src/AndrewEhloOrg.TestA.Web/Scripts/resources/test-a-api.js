angular.module('AndrewEhloOrg.TestA')
    .factory('AndrewEhloOrg.TestA.webApi', ['$resource', function ($resource) {
        return $resource('api/test-a');
    }]);
