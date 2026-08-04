import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import {
  Col,
  Container,
  Card,
  CardBody,
  CardHeader,
  Button,
  Row,
} from "reactstrap";
import LoadingIcon from "mdi-react/LoadingIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { GENERIC_CRUD } from "../../../../system";
import { systemActions } from "../../Redux/Actions";
import { globalSystemConstants } from "../../Constants";
import { setItemToStorage, getItemFromStorage } from "../../../../system";

const { UPDATE } = GENERIC_CRUD;

const PreferencePage = (props) => {
  let { supportedLanguages } = window.config;

  //Used for translation of key words.
  const { t, i18n } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex(
        (f) => f === globalSystemConstants.PREFERENCE_COMPONENT + type
      ),
    [props.spinnerActions]
  );

  const changeLanguage = (event) => {
    i18n.changeLanguage(event.target.value);
    setItemToStorage("locale", event.target.value);
  };

  // used for set locale
  const handleSubmit = () => {
    const dataToSend = {
      locale: getItemFromStorage("locale"),
      rtl: "ltr",
    };
    props.updateLang(props.userId, dataToSend);
  };

  return (
    <Container>
      <Row>
        <Col md="12">
          <Card>
            <CardHeader className="card-header">
              <div className="row">
                <Col md={4}>
                  <div className="d-flex">
                    <div className="page-title pt-2 mb-0">
                      <h3 className="page-title">{t("locale")} </h3>
                    </div>
                    {spinner(UPDATE) > -1 ? (
                      <div className="spinner pl-2">
                        <LoadingIcon />
                      </div>
                    ) : (
                      ""
                    )}
                  </div>
                </Col>
                <Col md={8} />
              </div>
            </CardHeader>
            <CardBody>
              <div className="row">
                <div className="col-12">
                  <AvForm>
                    <div className="row">
                      <div className="col-12">
                        <AvField
                          type="select"
                          name="locale"
                          label={t("locale")}
                          value={getItemFromStorage("locale")}
                          onChange={changeLanguage}
                          className="react-select font-size input-height"
                        >
                          {supportedLanguages.map((lng) => (
                            <option key={lng.value} value={lng.value}>
                              {lng.name}
                            </option>
                          ))}
                        </AvField>
                      </div>
                      <div className="col-12 text-center">
                        <Button
                          color="success"
                          className="btn btn-block"
                          type="button"
                          onClick={handleSubmit}
                        >
                          {t("save")}
                        </Button>
                      </div>
                    </div>
                  </AvForm>
                </div>
              </div>
            </CardBody>
          </Card>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  userId: state.authentication.userId,
  spinnerActions: state.system.spinnerActions,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  updateLang: (id, data) =>
    dispatch(systemActions.setPreferredLocale(id, data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(PreferencePage);
