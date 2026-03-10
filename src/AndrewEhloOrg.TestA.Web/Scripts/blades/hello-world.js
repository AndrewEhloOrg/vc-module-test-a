angular.module('AndrewEhloOrg.TestA')
    .controller('AndrewEhloOrg.TestA.helloWorldController', ['$scope', 'AndrewEhloOrg.TestA.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestA';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestA.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
